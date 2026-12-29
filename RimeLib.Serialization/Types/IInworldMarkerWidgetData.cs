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
	/// InworldMarkerWidgetData, declared in Incom, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom, Walrus, Whiteshark.<br/>
	/// </remarks>
	public interface IInworldMarkerWidgetData :
		IWSUIWidgetEntityData
	{
		/// <remarks>
		/// ZoneDefinition: 'InWorldMarkerWidgetZoneDefinition' in Walrus.<br/>
		/// Flags: none in Walrus.<br/>
		/// </remarks>
		IInWorldMarkerWidgetZoneDefinition? ZoneDefinition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsWithinRanges: 'InWorldMarkerWidgetWithinRangeInfo[]' in Walrus.<br/>
		/// Flags: none in Walrus.<br/>
		/// </remarks>
		IList<IInWorldMarkerWidgetWithinRangeInfo> IsWithinRanges
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DistanceUpdateDelta: 'Float32' in Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus.<br/>
		/// Default: 0.0 in Walrus.<br/>
		/// </remarks>
		float DistanceUpdateDelta
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
