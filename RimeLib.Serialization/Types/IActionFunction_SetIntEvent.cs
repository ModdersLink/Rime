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
	/// ActionFunction_SetIntEvent, declared in Beyond, Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Glacier.<br/>
	/// </remarks>
	public interface IActionFunction_SetIntEvent :
		IAnimationActionFunctionEvent
	{
		/// <remarks>
		/// Value: 'IntegerProvider' in Beyond, Glacier.<br/>
		/// Flags: none in Beyond, Glacier.<br/>
		/// </remarks>
		IIntegerProvider? Value
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GameStateInt: 'AntRef' in Beyond, Glacier.<br/>
		/// Flags: Blittable in Beyond, none in Glacier.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Beyond, { AssetRef: null } in Glacier.<br/>
		/// </remarks>
		IAntRef GameStateInt
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
