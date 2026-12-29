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
	/// EnlightenDbSystem, declared in NFS12, Venice.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in NFS12, Venice.<br/>
	/// </remarks>
	public interface IEnlightenDbSystem
	{
		/// <remarks>
		/// BoundingBox: 'AxisAlignedBox' in NFS12, Venice.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in NFS12, Venice.<br/>
		/// Default: { min: { x: 0.0, y: 0.0, z: 0.0 }, max: { x: 0.0, y: 0.0, z: 0.0 } } in NFS12, Venice.<br/>
		/// </remarks>
		IAxisAlignedBox BoundingBox
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AtlasStartX: 'UInt32' in NFS12, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12, Venice.<br/>
		/// Default: 0 in NFS12, Venice.<br/>
		/// </remarks>
		uint AtlasStartX
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AtlasStartY: 'UInt32' in NFS12, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12, Venice.<br/>
		/// Default: 0 in NFS12, Venice.<br/>
		/// </remarks>
		uint AtlasStartY
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OutputWidth: 'UInt32' in NFS12, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12, Venice.<br/>
		/// Default: 0 in NFS12, Venice.<br/>
		/// </remarks>
		uint OutputWidth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OutputHeight: 'UInt32' in NFS12, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12, Venice.<br/>
		/// Default: 0 in NFS12, Venice.<br/>
		/// </remarks>
		uint OutputHeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PixelCount: 'UInt32' in NFS12, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12, Venice.<br/>
		/// Default: 0 in NFS12, Venice.<br/>
		/// </remarks>
		uint PixelCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PixelSize: 'Float32' in NFS12, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12, Venice.<br/>
		/// Default: 0.0 in NFS12, Venice.<br/>
		/// </remarks>
		float PixelSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SystemId: 'Int32' in NFS12, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12, Venice.<br/>
		/// Default: 0 in NFS12, Venice.<br/>
		/// </remarks>
		int SystemId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Instances: 'EnlightenDbInstance[]' in NFS12, Venice.<br/>
		/// Flags: none in NFS12, Venice.<br/>
		/// </remarks>
		IList<IEnlightenDbInstance> Instances
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InputSystems: 'Int32[]' in NFS12, Venice.<br/>
		/// Flags: none in NFS12, Venice.<br/>
		/// </remarks>
		IList<int> InputSystems
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SystemCache: 'PrecomputeCache' in NFS12, Venice.<br/>
		/// Flags: none in NFS12, Venice.<br/>
		/// Default: { Guid: "00000000-0000-0000-0000-000000000000", Key: "", CachedDataEnable: false } in NFS12, Venice.<br/>
		/// </remarks>
		IPrecomputeCache SystemCache
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClusteringCache: 'PrecomputeCache' in NFS12, Venice.<br/>
		/// Flags: none in NFS12, Venice.<br/>
		/// Default: { Guid: "00000000-0000-0000-0000-000000000000", Key: "", CachedDataEnable: false } in NFS12, Venice.<br/>
		/// </remarks>
		IPrecomputeCache ClusteringCache
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PreClusteringCache: 'PrecomputeCache' in NFS12, Venice.<br/>
		/// Flags: none in NFS12, Venice.<br/>
		/// Default: { Guid: "00000000-0000-0000-0000-000000000000", Key: "", CachedDataEnable: false } in NFS12, Venice.<br/>
		/// </remarks>
		IPrecomputeCache PreClusteringCache
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LightTransportCache: 'PrecomputeCache' in NFS12, Venice.<br/>
		/// Flags: none in NFS12, Venice.<br/>
		/// Default: { Guid: "00000000-0000-0000-0000-000000000000", Key: "", CachedDataEnable: false } in NFS12, Venice.<br/>
		/// </remarks>
		IPrecomputeCache LightTransportCache
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VisibilityCache: 'PrecomputeCache' in NFS12, Venice.<br/>
		/// Flags: none in NFS12, Venice.<br/>
		/// Default: { Guid: "00000000-0000-0000-0000-000000000000", Key: "", CachedDataEnable: false } in NFS12, Venice.<br/>
		/// </remarks>
		IPrecomputeCache VisibilityCache
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TerrainSystem: 'Boolean' in NFS12, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12, Venice.<br/>
		/// Default: false in NFS12, Venice.<br/>
		/// </remarks>
		bool TerrainSystem
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
