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
	/// BoolProvider_IsPositionOnOrAboveNavMesh, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IBoolProvider_IsPositionOnOrAboveNavMesh :
		IBoolProvider
	{
		/// <remarks>
		/// Pathfinder: 'EntityProvider' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IEntityProvider? Pathfinder
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TestPosition: 'Vector3Provider' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IVector3Provider? TestPosition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AreaUsageFlags: 'UInt32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 4294967295 in Morrison.<br/>
		/// </remarks>
		uint AreaUsageFlags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AreaUsageFlagsMatchMode: 'BoolProvider_AboveNavMeshAreaUsageFlagsMatchMode' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 1 in Morrison.<br/>
		/// </remarks>
		BoolProvider_AboveNavMeshAreaUsageFlagsMatchMode AreaUsageFlagsMatchMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxHeight: 'Float32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 5.0 in Morrison.<br/>
		/// </remarks>
		float MaxHeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
