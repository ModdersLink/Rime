///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System;
using System.Collections.Generic;
using RimeLib.Frostbite.Core;

namespace Rime.Serialization.Types
{
	/// <summary>
	/// DecalCategoryConstructionInfo, declared in FC25.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in FC25.<br/>
	/// </remarks>
	public interface IDecalCategoryConstructionInfo
	{
		/// <remarks>
		/// CategoryName: 'CString' in FC25.<br/>
		/// Flags: LayoutImmutable in FC25.<br/>
		/// Default: "" in FC25.<br/>
		/// </remarks>
		string CategoryName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DecalConstructionInfo: 'DecalConstructionInfo[]' in FC25.<br/>
		/// Flags: none in FC25.<br/>
		/// </remarks>
		IList<IDecalConstructionInfo> DecalConstructionInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
