using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEditor;
using UnityEngine;
using Utils;
using UnityEngine.EventSystems;
using CustomExtensions;

class MapEditorWindow : EditorWindow
{
    private static MapEditorWindow window;

    private MapData mapData;

    private float cellScale = 0.5f;

    private float cellSpacing = 3;

    private Texture2D hexTex;
    private Texture2D realMapTex;
    private Material hexMaterial;

    private Vector2 scrollPos;
    private Vector2 lastMousePos;
    private Rect bgMapUV = new Rect(0.2f, 0.09f, 0.43f, 0.84f);

    private EditorState state = EditorState.TYPE_SET;

    private TileType currentSetType = TileType.EMPTY;
    private bool currentSetSpawn = true;
    private bool showTypeWithSpawn = true;
    private bool canOverrideVoidTiles = false;

    private bool isFilling;
    private int brushSize = 1;

    private readonly Vector2Int[,] hexNeighbours = new Vector2Int[,]
    {
        {
            new Vector2Int(+1, 0), new Vector2Int(1, -1), new Vector2Int(0, -1),
            new Vector2Int(-1, -1), new Vector2Int(-1, 0), new Vector2Int(0, +1)
        },
        {
            new Vector2Int(+1,  1), new Vector2Int(+1, 0), new Vector2Int( 0, -1),
            new Vector2Int(-1,  0), new Vector2Int( -1, +1), new Vector2Int(0, +1)
        }
    };

    private readonly Dictionary<TileType, Color> tileType2ColourDict = new Dictionary<TileType, Color>
    {
        { TileType.VOID, Color.clear },
        { TileType.EMPTY, Color.white },
        { TileType.SMALL_FOLIAGE, new Color(0x75 / 255f, 0xE3 / 255f, 0x5A / 255f) },
        { TileType.BIG_FOLIAGE, new Color(0x57 / 255f, 0xA4 / 255f, 0x44 / 255f) },
        { TileType.SMALL_ROCK, Color.gray },
        { TileType.BIG_ROCK, Color.black },
        { TileType.WATER, Color.blue }
    };

    [MenuItem("Window/Map Editor")]
    public static void ShowWindow()
    {
        window = GetWindow(typeof(MapEditorWindow)) as MapEditorWindow;
        window.position = new Rect(400, 100, 700, 800);
    }

    private void OnEnable()
    {
        mapData = Utils.FileUtil.LoadJsonFromResources<MapData>("SaveData/map_data");

        hexTex = EditorGUIUtility.Load("hex.png") as Texture2D;
        realMapTex = EditorGUIUtility.Load("seven_stories_map.jpg") as Texture2D;
        hexMaterial = EditorGUIUtility.Load("HexMat.mat") as Material;
    }

    private void OnGUI()
    {
        Color defaultUICol = GUI.backgroundColor;

        GUILayout.BeginVertical();

        // tools
        GUILayout.BeginArea(new Rect(0, 0, position.width, 200));

        GUILayout.BeginHorizontal();

        GUIStyle style = new GUIStyle();
        style.alignment = TextAnchor.MiddleRight;

        GUILayout.Label("Map Scale", style, GUILayout.Width(100));
        cellScale = GUILayout.HorizontalSlider(cellScale, 0.01f, 1, GUILayout.MinWidth(200));

        GUILayout.Label("Spacing", style, GUILayout.Width(100));
        cellSpacing = GUILayout.HorizontalSlider(cellSpacing, 0, 40, GUILayout.MinWidth(200));

        GUILayout.Space(50);

        GUILayout.Label("Mode:", style, GUILayout.Width(100));
        GUI.backgroundColor = state == EditorState.TYPE_SET ? Color.blue : defaultUICol;
        if (GUILayout.Button("Set Tile Types"))
            state = EditorState.TYPE_SET;
        GUI.backgroundColor = state == EditorState.SPAWN_SET ? Color.blue : defaultUICol;
        if (GUILayout.Button("Set spawn areas"))
            state = EditorState.SPAWN_SET;
        GUI.backgroundColor = state == EditorState.BG_MAP_SET ? Color.blue : defaultUICol;
        if (GUILayout.Button("Set bg map"))
            state = EditorState.BG_MAP_SET;
        GUI.backgroundColor = defaultUICol;

        GUILayout.EndHorizontal();

        if (state == EditorState.TYPE_SET)
        {
            GUILayout.BeginHorizontal();

            GUILayout.Label("Tile Keys:");
            foreach (var kv in tileType2ColourDict)
            {
                style = new GUIStyle();
                style.normal.textColor = kv.Value;
                GUILayout.Label(kv.Key.ToString(), style);
            }

            GUILayout.EndHorizontal();

            GUILayout.BeginHorizontal();

            canOverrideVoidTiles = GUILayout.Toggle(canOverrideVoidTiles, "Override Voids", GUILayout.Width(100));

            GUILayout.Label("Current tile set type:");

            foreach (TileType type in tileType2ColourDict.Keys)
            {
                if (type == currentSetType)
                    GUI.backgroundColor = Color.blue;

                if (GUILayout.Button(type.ToString()))
                    currentSetType = type;

                GUI.backgroundColor = defaultUICol;
            }

            GUILayout.EndHorizontal();
        }
        else if (state == EditorState.SPAWN_SET)
        {
            GUILayout.BeginHorizontal();
            currentSetSpawn = GUILayout.Toggle(currentSetSpawn, "Set can alien spawn");
            showTypeWithSpawn = GUILayout.Toggle(showTypeWithSpawn, "Show tile types");
            GUILayout.EndHorizontal();
        }
        else if (state == EditorState.BG_MAP_SET)
        {
            GUILayout.BeginHorizontal();

            bgMapUV = EditorGUILayout.RectField(bgMapUV);

            GUILayout.EndHorizontal();
        }

        GUILayout.BeginHorizontal();
        GUILayout.Label("Tile set brush", GUILayout.ExpandWidth(true));
        if (!isFilling)
            GUI.backgroundColor = Color.blue;
        if (GUILayout.Button("Point"))
            isFilling = false;
        if (isFilling)
            GUI.backgroundColor = Color.blue;
        else
            GUI.backgroundColor = defaultUICol;

        if (!isFilling)
        {
            GUILayout.Label("1", GUILayout.Width(20));
            brushSize = (int)GUILayout.HorizontalSlider(brushSize, 1, 6);
            GUILayout.Label("6", GUILayout.Width(20));
        }

        if (GUILayout.Button("Fill"))
            isFilling = true;
        GUI.backgroundColor = defaultUICol;

        GUILayout.EndHorizontal();

        if (GUILayout.Button("Update Map"))
        {
            Utils.FileUtil.SaveAsJsonToResources("map_data", mapData);
            AssetDatabase.Refresh();
        }

        GUILayout.EndArea();

        // hexes

        Rect lowestHexRect = GetRectForHex(0, mapData.GridHeight);
        Rect largestHexRect = GetRectForHex(mapData.GridWidth, 0);

        float scrollWidth = largestHexRect.xMax - lowestHexRect.xMin;
        float scrollHeight = largestHexRect.yMax - lowestHexRect.yMin;
    
        scrollPos = GUI.BeginScrollView(new Rect(0, 100, position.width, position.height - 100), scrollPos, new Rect(0, 0, scrollWidth, scrollHeight));

        // draw bg image
        GUI.DrawTextureWithTexCoords(
            new Rect(0, 0, scrollWidth, scrollHeight),
            realMapTex,
            bgMapUV
        );

        for (int row = mapData.GridHeight - 1; row >= 0; row--)
        {
            for (int col = 0; col < mapData.GridWidth; col++)
            {
                HexTile tile = mapData.Tiles[mapData.GridWidth * row + col];
                if (tile.type != TileType.VOID)
                {
                    Color tileCol = Color.white;
                    if (tileType2ColourDict.ContainsKey(tile.type))
                        tileCol = tileType2ColourDict[tile.type];

                    if (tile.canAlienSpawn)
                    {
                        if (showTypeWithSpawn)
                            tileCol += new Color(0.2f, 0.2f, 0.2f);
                        else
                            tileCol = Color.red;
                    }

                    GUI.DrawTexture(GetRectForHex(col, row), hexTex, ScaleMode.StretchToFill, true, 1, tileCol, 0, 0);
                }
            }
        }

        GUI.EndScrollView();

        GUILayout.EndVertical();

        Event currentEvent = Event.current;

        if (currentEvent.isMouse)
        {
            if (currentEvent.type == EventType.MouseDown)
                lastMousePos = currentEvent.mousePosition;

            for (int i = 0; i < 100; i++)
            {
                Vector2 pos = Vector2.Lerp(lastMousePos, currentEvent.mousePosition, (float)i / 100);

                Vector2Int hex = GetHexFromPos(pos - new Vector2(0, 100) + scrollPos);

                List<Vector2Int> hexes = new List<Vector2Int>() { hex };

                for (int b = 0; b < brushSize - 1; b++)
                    hexes = GetHexNeighbours(hexes);

                hexes = hexes.Distinct().ToList();

                for (int j = 0; j < hexes.Count; j++)
                {
                    if (hexes[j].x < 0 || hexes[j].x >= mapData.GridWidth || hexes[j].y < 0 || hexes[j].y >= mapData.GridHeight)
                    {

                    }
                    else
                    {
                        if (state == EditorState.TYPE_SET)
                        {
                            if (mapData.Tiles[mapData.GridWidth * hexes[j].y + hexes[j].x].type != TileType.VOID || canOverrideVoidTiles)
                                mapData.Tiles[mapData.GridWidth * hexes[j].y + hexes[j].x].type = currentSetType;
                        }
                        else if (state == EditorState.SPAWN_SET)
                        {
                            if (mapData.Tiles[mapData.GridWidth * hexes[j].y + hexes[j].x].type != TileType.VOID)
                                mapData.Tiles[mapData.GridWidth * hexes[j].y + hexes[j].x].canAlienSpawn = currentSetSpawn;
                        }
                    }
                }
            }

            Repaint();

            lastMousePos = currentEvent.mousePosition;
        }
    }

    private List<Vector2Int> GetHexNeighbours(List<Vector2Int> hexes)
    {
        List<Vector2Int> neighbours = new List<Vector2Int>(hexes);

        foreach (Vector2Int h in hexes)
        {
            int parity = h.x & 1;
            for (int i = 0; i < 6; i++)
                neighbours.Add(new Vector2Int(h.x + hexNeighbours[parity, i].x, h.y + hexNeighbours[parity, i].y));
        }

        return neighbours;
    }

    private Rect GetRectForHex(int col, int row)
    {
        return new Rect(
            col * (hexTex.width * 0.866f + cellSpacing) * cellScale, 
            (((mapData.GridHeight - 1 - row) + (col % 2 == 0 ? 0.5f : 0))) * (hexTex.height + cellSpacing + 3) * cellScale, 
            (hexTex.width) * cellScale, 
            (hexTex.height) * cellScale
        );
    }

    private Vector2Int GetHexFromPos(Vector2 position)
    {
        int col = Mathf.FloorToInt(position.x / ((hexTex.width * 0.866f + cellSpacing) * cellScale));
        int row = mapData.GridHeight - 1 - Mathf.FloorToInt(position.y / ((hexTex.height + cellSpacing + 3) * cellScale) - (col % 2 == 0 ? 0.5f : 0));

        return new Vector2Int(col, row);
    }

    private enum EditorState
    {
        TYPE_SET, SPAWN_SET, BG_MAP_SET
    }
}