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
	/// NFSRoadTransitionLaneData, declared in Genesis, Jupiter, NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis, Jupiter, NFS12.<br/>
	/// </remarks>
	public interface INFSRoadTransitionLaneData :
		IDataContainer
	{
		/// <remarks>
		/// Material: 'NFSRoadMaterial' in Genesis, Jupiter, NFS12.<br/>
		/// Flags: none in Genesis, Jupiter, NFS12.<br/>
		/// </remarks>
		INFSRoadMaterial? Material
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StartU: 'Float32' in Genesis, Jupiter, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter, NFS12.<br/>
		/// Default: 0.0 in Genesis, Jupiter, NFS12.<br/>
		/// </remarks>
		float StartU
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EndU: 'Float32' in Genesis, Jupiter, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter, NFS12.<br/>
		/// Default: 1.0 in Genesis, Jupiter, NFS12.<br/>
		/// </remarks>
		float EndU
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StartV: 'Float32' in Genesis, Jupiter, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter, NFS12.<br/>
		/// Default: 0.0 in Genesis, Jupiter, NFS12.<br/>
		/// </remarks>
		float StartV
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EndV: 'Float32' in Genesis, Jupiter, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter, NFS12.<br/>
		/// Default: 1.0 in Genesis, Jupiter, NFS12.<br/>
		/// </remarks>
		float EndV
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MergeEnd: 'Int32' in Genesis, Jupiter, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter, NFS12.<br/>
		/// Default: 0 in Genesis, Jupiter, NFS12.<br/>
		/// </remarks>
		int MergeEnd
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MergeStart: 'Int32' in Genesis, Jupiter, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter, NFS12.<br/>
		/// Default: 0 in Genesis, Jupiter, NFS12.<br/>
		/// </remarks>
		int MergeStart
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Direction: 'ELaneDirection' in Genesis, Jupiter, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter, none in NFS12.<br/>
		/// Default: 1 in Genesis, Jupiter, NFS12.<br/>
		/// </remarks>
		ELaneDirection Direction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LaneType: 'ELaneType' in Genesis, Jupiter, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter, none in NFS12.<br/>
		/// Default: 8 in Genesis, Jupiter, NFS12.<br/>
		/// </remarks>
		ELaneType LaneType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// USpecificationMethod: 'EUVCoordSpecificationMethod' in Genesis, Jupiter, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter, none in NFS12.<br/>
		/// Default: 1 in Genesis, Jupiter, NFS12.<br/>
		/// </remarks>
		EUVCoordSpecificationMethod USpecificationMethod
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VSpecificationMethod: 'EUVCoordSpecificationMethod' in Genesis, Jupiter, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter, none in NFS12.<br/>
		/// Default: 3 in Genesis, Jupiter, NFS12.<br/>
		/// </remarks>
		EUVCoordSpecificationMethod VSpecificationMethod
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LengthPerUnitV: 'Float32' in Genesis, Jupiter, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter, NFS12.<br/>
		/// Default: 1.0 in Genesis, Jupiter, NFS12.<br/>
		/// </remarks>
		float LengthPerUnitV
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LengthSourceV: 'ELengthSource' in Genesis, Jupiter, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter, none in NFS12.<br/>
		/// Default: 0 in Genesis, Jupiter, NFS12.<br/>
		/// </remarks>
		ELengthSource LengthSourceV
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UVEdgeMode: 'EUVEdgeMode' in Genesis, Jupiter.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter.<br/>
		/// Default: 0 in Genesis, Jupiter.<br/>
		/// </remarks>
		EUVEdgeMode UVEdgeMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpeedLimit: 'Int32' in Genesis, Jupiter.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter.<br/>
		/// Default: -1 in Genesis, Jupiter.<br/>
		/// </remarks>
		int SpeedLimit
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DensityScalar: 'Float32' in Genesis, Jupiter.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter.<br/>
		/// Default: 1.0 in Genesis, Jupiter.<br/>
		/// </remarks>
		float DensityScalar
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SubLaneControl: 'NFSRoadSubLaneControl' in Genesis, Jupiter.<br/>
		/// Flags: none in Genesis, Jupiter.<br/>
		/// Default: { SubLanes: null, SubLaneEdgePreference: 0 } in Genesis, Jupiter.<br/>
		/// </remarks>
		INFSRoadSubLaneControl SubLaneControl
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsBanked: 'Boolean' in Genesis, Jupiter, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter, NFS12.<br/>
		/// Default: false in Genesis, Jupiter, NFS12.<br/>
		/// </remarks>
		bool IsBanked
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
