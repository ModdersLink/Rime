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
	/// OpticksGameCameraDataList, declared in FC25.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25.<br/>
	/// </remarks>
	public interface IOpticksGameCameraDataList :
		IDataContainer
	{
		/// <remarks>
		/// Array: 'OpticksGameCameraData[]' in FC25.<br/>
		/// Flags: none in FC25.<br/>
		/// </remarks>
		IList<IOpticksGameCameraData?> Array
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
