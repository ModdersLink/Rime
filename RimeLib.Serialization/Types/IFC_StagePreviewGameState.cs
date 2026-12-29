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
	/// FC_StagePreviewGameState, declared in Beyond, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Beyond, ValueType in Morrison.<br/>
	/// </remarks>
	public interface IFC_StagePreviewGameState
	{
		/// <remarks>
		/// GameStateRef: 'AntRef' in Beyond, Morrison.<br/>
		/// Flags: Blittable in Beyond, none in Morrison.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Beyond, { AssetRef: null } in Morrison.<br/>
		/// </remarks>
		IAntRef GameStateRef
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Value: 'Boolean' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: false in Beyond, Morrison.<br/>
		/// </remarks>
		bool Value
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
