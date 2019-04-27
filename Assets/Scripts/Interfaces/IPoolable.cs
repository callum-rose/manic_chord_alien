public interface IPoolable {

    // Called when an object is instantiated in the pool to initialise references
    void Init();

    // Called to reset an object when it is pooled
    void Reset();
}