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
	/// StreamSectionSet, declared in Genesis, NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis, NFS12.<br/>
	/// </remarks>
	public interface IStreamSectionSet :
		IDataContainer
	{
		/// <remarks>
		/// Id: 'UInt32' in Genesis, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, NFS12.<br/>
		/// Default: 0 in Genesis, NFS12.<br/>
		/// </remarks>
		uint Id
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Sections: 'StreamerSectionRef[]' in Genesis, NFS12.<br/>
		/// Flags: none in Genesis, NFS12.<br/>
		/// </remarks>
		IList<IStreamerSectionRef> Sections
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StaticSubLevels: 'SubWorldData[]' in Genesis, NFS12.<br/>
		/// Flags: none in Genesis, NFS12.<br/>
		/// </remarks>
		IList<ISubWorldData?> StaticSubLevels
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TerrainResolutionLayouts: 'VirtualRasterQuadtreeData[]' in Genesis, NFS12.<br/>
		/// Flags: none in Genesis, NFS12.<br/>
		/// </remarks>
		IList<IVirtualRasterQuadtreeData?> TerrainResolutionLayouts
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowTerrainFreeStreaming: 'Boolean' in Genesis, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, NFS12.<br/>
		/// Default: true in Genesis, NFS12.<br/>
		/// </remarks>
		bool AllowTerrainFreeStreaming
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
