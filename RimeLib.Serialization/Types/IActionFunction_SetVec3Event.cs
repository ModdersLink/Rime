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
	/// ActionFunction_SetVec3Event, declared in Beyond, Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Glacier.<br/>
	/// </remarks>
	public interface IActionFunction_SetVec3Event :
		IAnimationActionFunctionEvent
	{
		/// <remarks>
		/// Value: 'Vector3Provider' in Beyond, Glacier.<br/>
		/// Flags: none in Beyond, Glacier.<br/>
		/// </remarks>
		IVector3Provider? Value
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GameStateVec3: 'AntRef' in Beyond, Glacier.<br/>
		/// Flags: Blittable in Beyond, none in Glacier.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Beyond, { AssetRef: null } in Glacier.<br/>
		/// </remarks>
		IAntRef GameStateVec3
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
