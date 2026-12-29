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
	/// StaticTileCellEntityData, declared in Incom.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom.<br/>
	/// </remarks>
	public interface IStaticTileCellEntityData :
		ILogicReferenceObjectData
	{
		/// <remarks>
		/// InclusionSettings: 'UIElementInclusionSettings' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// Default: { CustomInclusionCritera: null, IsSingleplayerLayer: true, IsMultiplayerLayer: true, IsSDLayer: true, IsHDLayer: true } in Incom.<br/>
		/// </remarks>
		IUIElementInclusionSettings InclusionSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TelemetryId: 'CString' in Incom.<br/>
		/// Flags: LayoutImmutable in Incom.<br/>
		/// Default: "" in Incom.<br/>
		/// </remarks>
		string TelemetryId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
