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
	/// RouteDecoratorEntityData, declared in Genesis, Havana, Jupiter, NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis, Havana, Jupiter, NFS12.<br/>
	/// </remarks>
	public interface IRouteDecoratorEntityData :
		IEntityData
	{
		/// <remarks>
		/// PctChance: 'Float32' in Genesis, Havana, Jupiter, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Havana, Jupiter, NFS12.<br/>
		/// Default: 100.0 in Genesis, Havana, Jupiter, NFS12.<br/>
		/// </remarks>
		float PctChance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsSecret: 'Boolean' in Genesis, Havana, Jupiter, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Havana, Jupiter, NFS12.<br/>
		/// Default: false in Genesis, Havana, Jupiter, NFS12.<br/>
		/// </remarks>
		bool IsSecret
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExcludeForExpert: 'Boolean' in Genesis, Havana, Jupiter, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Havana, Jupiter, NFS12.<br/>
		/// Default: false in Genesis, Havana, Jupiter, NFS12.<br/>
		/// </remarks>
		bool ExcludeForExpert
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Point: 'NFSRoadLocatorPathPoint' in Havana, Jupiter, NFS12.<br/>
		/// Flags: Blittable in Havana, Jupiter, none in NFS12.<br/>
		/// Default: { Position: { x: 0.0, y: 0.0, z: 0.0 }, Direction: 0, AiSegmentId: -1 } in Havana, Jupiter, NFS12.<br/>
		/// </remarks>
		INFSRoadLocatorPathPoint Point
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
