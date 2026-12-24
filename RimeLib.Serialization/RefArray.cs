using System.Collections.Generic;

namespace RimeLib.Serialization;

/// <summary>An array of references, of whatever type they are to.</summary>
public interface IRefArray
{
    void AddRef(CtrRefBase p_Ref);
}

public class RefArray<T> : List<CtrRef<T>>, IRefArray
    where T : DataContainerBase
{
    public void AddRef(CtrRefBase p_Ref)
    {
        var s_Ref = new CtrRef<T>();
        s_Ref.SetValue(p_Ref);
        Add(s_Ref);
    }
}