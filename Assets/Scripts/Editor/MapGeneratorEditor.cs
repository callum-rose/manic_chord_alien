using UnityEditor;
using System.Collections.Generic;
using UnityEngine;
using Utils;

[CustomEditor(typeof(MapGenerator))]
public class MapGeneratorEditor : Editor {

    string coordinatesString = "";

    Vector2 scrollPos;

    public override void OnInspectorGUI()
    {
        MapGenerator mapGenerator = target as MapGenerator;

        DrawDefaultInspector();

        GUILayout.BeginVertical();

        if (GUILayout.Button("Generate"))
        {
            MapData data = mapGenerator.CreateMapData();
            Utils.FileUtil.SaveAsJsonToResources("map_data", data);
            Debug.Log("Generated Map");
        }

        if (GUILayout.Button("Serialise Dolly"))
        {
            MapData map = Utils.FileUtil.LoadJsonFromResources<MapData>("SaveData/map_data");
            map.PreGameDollyTrackWaypoints = mapGenerator.GetDollyPoints();
            Utils.FileUtil.SaveAsJsonToResources("map_data", map);
        }

        GUILayout.Label("Input", EditorStyles.boldLabel);

        scrollPos = GUILayout.BeginScrollView(scrollPos, GUILayout.Height(100));

        coordinatesString = GUILayout.TextArea(coordinatesString, GUILayout.ExpandHeight(true));

        GUILayout.EndScrollView();

        if (GUILayout.Button("Try Parse Coordinates"))
        {
            List<Coordinate> coords;
            if (TryParseCoords(coordinatesString, out coords))
                mapGenerator.perimeterCoordinates = coords;
        }

        GUILayout.EndVertical();
    }

    private bool TryParseCoords(string data, out List<Coordinate> coordinates)
    {
        coordinates = new List<Coordinate>();

        string[] coordStrings = data.Split('\n');

        if (coordStrings.Length <= 2)
        {
            Debug.Log("Only read " + coordStrings.Length + " coordinates. Need more!");
            return false;
        }

        foreach (string s in coordStrings)
        {
            string[] splitCoord = s.Split(',', ' ');
            if (splitCoord.Length != 2)
            {
                Debug.Log("Coord string " + s + " doesn't seem to have a lat and a lon");
                return false;
            }

            string latString = splitCoord[0];
            string lonString = splitCoord[1];

            float lat, lon;
            if (!float.TryParse(latString, out lat))
            {
                Debug.Log("Couldn't parse lat " + latString);
                return false;
            }
            if (!float.TryParse(lonString, out lon))
            {
                Debug.Log("Couldn't parse lon " + latString);
                return false;
            }

            Coordinate parsedCoord = new Coordinate(lat, lon);

            coordinates.Add(parsedCoord);
        }

        Debug.Log("Succesfully parsed the coordinates!");

        return true;
    }
}
