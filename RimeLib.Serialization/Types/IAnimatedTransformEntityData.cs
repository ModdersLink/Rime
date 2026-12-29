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
	/// AnimatedTransformEntityData, declared in Havana, Jupiter, NFS12, PVZGW1, Venice, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Havana, Jupiter, NFS12, PVZGW1, Venice, Warsaw.<br/>
	/// </remarks>
	public interface IAnimatedTransformEntityData :
		IEntityData
	{
		/// <remarks>
		/// Animatable: 'AntRef' in Havana, Jupiter, NFS12, PVZGW1, Venice, Warsaw.<br/>
		/// Flags: Blittable in Havana, Jupiter, PVZGW1, Warsaw, none in NFS12, Venice.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Havana, Jupiter, PVZGW1, Warsaw, { AssetId: -1 } in NFS12, Venice.<br/>
		/// </remarks>
		IAntRef Animatable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Controller: 'AntRef' in Havana, Jupiter, NFS12, PVZGW1, Venice, Warsaw.<br/>
		/// Flags: Blittable in Havana, Jupiter, PVZGW1, Warsaw, none in NFS12, Venice.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Havana, Jupiter, PVZGW1, Warsaw, { AssetId: -1 } in NFS12, Venice.<br/>
		/// </remarks>
		IAntRef Controller
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BoneName: 'CString' in Havana, Jupiter, NFS12, PVZGW1, Venice, Warsaw.<br/>
		/// Flags: LayoutImmutable in Havana, Jupiter, NFS12, PVZGW1, Venice, Warsaw.<br/>
		/// Default: "" in Havana, Jupiter, NFS12, PVZGW1, Venice, Warsaw.<br/>
		/// </remarks>
		string BoneName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExternalTime: 'Float32' in Havana, Jupiter, NFS12, PVZGW1, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, Jupiter, NFS12, PVZGW1, Venice, Warsaw.<br/>
		/// Default: -1.0 in Havana, Jupiter, NFS12, PVZGW1, Venice, Warsaw.<br/>
		/// </remarks>
		float ExternalTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
