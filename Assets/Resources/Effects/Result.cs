using UnityEngine;

public struct Result {

    public static readonly Result Empty = new Result();

    public readonly GameObject ResultObject;

    public Result(
        GameObject resultObject = null
        ) : this() {
        ResultObject = resultObject;
    }

}
