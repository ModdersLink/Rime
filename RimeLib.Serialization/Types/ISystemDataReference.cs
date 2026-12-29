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
	/// SystemDataReference, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface ISystemDataReference :
		IDataContainer
	{
		/// <remarks>
		/// System: 'SystemData' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		ISystemData? System
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BundleRef: 'BlueprintBundleReference' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// Default: { Name: "", Settings: { Heap: { HeapType: 3, InitialSize: 0, AllowGrow: true }, BundleSettingsInfo: { GroupIdentifier: 0, GroupName: "" }, DynamicBundle: false }, Parents: null, ContainsControllable: false } in Contact.<br/>
		/// </remarks>
		IBlueprintBundleReference BundleRef
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Destinations: 'DestinationPair[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<IDestinationPair> Destinations
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// JumpPoints: 'Guid[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<Guid> JumpPoints
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// X: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 0.0 in Contact.<br/>
		/// </remarks>
		float X
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Y: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 0.0 in Contact.<br/>
		/// </remarks>
		float Y
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Z: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 0.0 in Contact.<br/>
		/// </remarks>
		float Z
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NeighboringSystems: 'SystemDataReference[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<ISystemDataReference?> NeighboringSystems
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NeighboringSystemsInfo: 'NeighboringSystemInfo[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<INeighboringSystemInfo> NeighboringSystemsInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsLocked: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool IsLocked
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
