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
	/// WorldAnchorBlueprintSpawnReferenceObjectData, declared in Beyond, Glacier, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Glacier, Morrison.<br/>
	/// Default of BlueprintSpawnBaseData.SaveState: false in Beyond, Morrison.<br/>
	/// Default of DSBlueprintSpawnBaseData.SaveState: false in Glacier.<br/>
	/// </remarks>
	public interface IWorldAnchorBlueprintSpawnReferenceObjectData :
		IBlueprintSpawnBaseData,
		IDSBlueprintSpawnBaseData
	{
		/// <remarks>
		/// AnchorSearchTransform: 'LinearTransform' in Beyond, Glacier, Morrison.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Morrison, Blittable in Glacier.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Beyond, Morrison, { Right: { X: 1.0, Y: 0.0, Z: 0.0 }, Up: { X: 0.0, Y: 1.0, Z: 0.0 }, Forward: { X: 0.0, Y: 0.0, Z: 1.0 }, Trans: { X: 0.0, Y: 0.0, Z: 0.0 } } in Glacier.<br/>
		/// </remarks>
		ILinearTransform AnchorSearchTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AnchorConditions: 'AnchorConditions[]' in Beyond, Glacier, Morrison.<br/>
		/// Flags: none in Beyond, Glacier, Morrison.<br/>
		/// </remarks>
		IList<IAnchorConditions> AnchorConditions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WorldAnchorSearchType: 'WorldAnchorSearchTypeBase' in Beyond, Glacier, Morrison.<br/>
		/// Flags: none in Beyond, Glacier, Morrison.<br/>
		/// </remarks>
		IWorldAnchorSearchTypeBase? WorldAnchorSearchType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseTransformAsFallbackSpawnPoint: 'Boolean' in Beyond, Glacier, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison, Blittable in Glacier.<br/>
		/// Default: true in Beyond, Glacier, Morrison.<br/>
		/// </remarks>
		bool UseTransformAsFallbackSpawnPoint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
