public interface IInitialisable {

    bool Initialised { get; set; }

    void Init();
}