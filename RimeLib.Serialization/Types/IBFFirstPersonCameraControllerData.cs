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
	/// BFFirstPersonCameraControllerData, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IBFFirstPersonCameraControllerData :
		ICameraControllerData
	{
		/// <remarks>
		/// IsFirstPerson: 'DynamicCameraBoolean' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { Variable: null, Value: true } in Glacier.<br/>
		/// </remarks>
		IDynamicCameraBoolean IsFirstPerson
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
