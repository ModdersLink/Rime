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
	/// MeshCustomizationNetworkComponentData, declared in Excalibur, Genesis, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Genesis, Roboto.<br/>
	/// </remarks>
	public interface IMeshCustomizationNetworkComponentData :
		IGameComponentData
	{
		/// <remarks>
		/// SharedBundleReference: 'SharedBundleReference' in Excalibur, Roboto.<br/>
		/// Flags: none in Excalibur, Roboto.<br/>
		/// Default: { Name: "", Heap: { HeapType: -644799530, InitialSize: 0, AllowGrow: true } } in Excalibur, { Heap: { InitialSize: 0, HeapType: -644799530, AllowGrow: true }, Name: "" } in Roboto.<br/>
		/// </remarks>
		ISharedBundleReference SharedBundleReference
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpawnWithMeshes: 'Boolean' in Excalibur, Genesis, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Roboto.<br/>
		/// Default: true in Excalibur, Genesis, Roboto.<br/>
		/// </remarks>
		bool SpawnWithMeshes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OwnedMeshCollection: 'ObjectCollectionBlueprint' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IObjectCollectionBlueprint? OwnedMeshCollection
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
