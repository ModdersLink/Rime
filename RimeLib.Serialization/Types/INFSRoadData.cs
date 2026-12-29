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
	/// NFSRoadData, declared in Genesis, Jupiter, NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis, Jupiter, NFS12.<br/>
	/// </remarks>
	public interface INFSRoadData :
		INFSSplineData
	{
		/// <summary>
		/// The type of NFSRoadData.CollisionMaterialPair, which differs between games.
		/// </summary>
		/// <remarks>
		/// IMaterialDecl: 'MaterialDecl' from Genesis, Jupiter.<br/>
		/// IMaterialContainerPair?: 'MaterialContainerPair' from NFS12.<br/>
		/// </remarks>
		public union CollisionMaterialPairUnion(IMaterialDecl, IMaterialContainerPair?);

		/// <remarks>
		/// WorldTransform: 'LinearTransform' in Genesis, Jupiter, NFS12.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Genesis, Jupiter, NFS12.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Genesis, Jupiter, NFS12.<br/>
		/// </remarks>
		ILinearTransform WorldTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Transitions: 'NFSRoadTransitionData[]' in Genesis, Jupiter, NFS12.<br/>
		/// Flags: none in Genesis, Jupiter, NFS12.<br/>
		/// </remarks>
		IList<INFSRoadTransitionData?> Transitions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProfileMarkers: 'NFSRoadProfileMarkerData[]' in Genesis, Jupiter, NFS12.<br/>
		/// Flags: none in Genesis, Jupiter, NFS12.<br/>
		/// </remarks>
		IList<INFSRoadProfileMarkerData?> ProfileMarkers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Banks: 'NFSRoadBankData[]' in Genesis, Jupiter, NFS12.<br/>
		/// Flags: none in Genesis, Jupiter, NFS12.<br/>
		/// </remarks>
		IList<INFSRoadBankData?> Banks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HoudiniMarkers: 'NFSRoadHoudiniMarkerData[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<INFSRoadHoudiniMarkerData?> HoudiniMarkers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Gaps: 'NFSRoadGapData[]' in Genesis, Jupiter, NFS12.<br/>
		/// Flags: none in Genesis, Jupiter, NFS12.<br/>
		/// </remarks>
		IList<INFSRoadGapData?> Gaps
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Verges: 'NFSRoadVergeData[]' in Genesis, Jupiter, NFS12.<br/>
		/// Flags: none in Genesis, Jupiter, NFS12.<br/>
		/// </remarks>
		IList<INFSRoadVergeData?> Verges
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AIMarkers: 'NFSRoadAIMarker[]' in Genesis, Jupiter, NFS12.<br/>
		/// Flags: none in Genesis, Jupiter, NFS12.<br/>
		/// </remarks>
		IList<INFSRoadAIMarker?> AIMarkers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TextureModifiers: 'NFSRoadTextureModifierData[]' in Genesis, Jupiter, NFS12.<br/>
		/// Flags: none in Genesis, Jupiter, NFS12.<br/>
		/// </remarks>
		IList<INFSRoadTextureModifierData?> TextureModifiers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Locators: 'NFSRoadLocatorData[]' in Genesis, Jupiter, NFS12.<br/>
		/// Flags: none in Genesis, Jupiter, NFS12.<br/>
		/// </remarks>
		IList<INFSRoadLocatorData?> Locators
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TessellationControl: 'NFSRoadTessellationControl' in Genesis, Jupiter, NFS12.<br/>
		/// Flags: none in Genesis, Jupiter, NFS12.<br/>
		/// </remarks>
		INFSRoadTessellationControl? TessellationControl
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugControl: 'NFSRoadDebugControl' in Genesis, Jupiter, NFS12.<br/>
		/// Flags: none in Genesis, Jupiter, NFS12.<br/>
		/// </remarks>
		INFSRoadDebugControl? DebugControl
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CollisionMaterialPair: 'MaterialDecl' in Genesis, Jupiter, 'MaterialContainerPair' in NFS12.<br/>
		/// Flags: Blittable in Genesis, Jupiter, none in NFS12.<br/>
		/// Default: { Packed: 0 } in Genesis, Jupiter.<br/>
		/// </remarks>
		CollisionMaterialPairUnion CollisionMaterialPair
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RoadName: 'CString' in Genesis, Jupiter.<br/>
		/// Flags: LayoutImmutable in Genesis, Jupiter.<br/>
		/// Default: "" in Genesis, Jupiter.<br/>
		/// </remarks>
		string RoadName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StickToTerrain: 'Boolean' in Genesis, Jupiter, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter, NFS12.<br/>
		/// Default: true in Genesis, Jupiter, NFS12.<br/>
		/// </remarks>
		bool StickToTerrain
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ControlsAlwaysVisible: 'Boolean' in Genesis, Jupiter, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter, NFS12.<br/>
		/// Default: false in Genesis, Jupiter, NFS12.<br/>
		/// </remarks>
		bool ControlsAlwaysVisible
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
