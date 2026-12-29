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
	/// CustomizableVehicleRenderingComponentData, declared in Excalibur, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Roboto.<br/>
	/// </remarks>
	public interface ICustomizableVehicleRenderingComponentData :
		IGameComponentData
	{
		/// <summary>
		/// The type of CustomizableVehicleRenderingComponentData.OnVisible, which differs between games.
		/// </summary>
		/// <remarks>
		/// OnVisibleDelegate: 'OnVisibleDelegate' from Excalibur.<br/>
		/// IFunctionDelegateRef: 'FunctionDelegateRef' from Roboto.<br/>
		/// </remarks>
		public union OnVisibleUnion(OnVisibleDelegate, IFunctionDelegateRef);

		/// <remarks>
		/// OnVisible: 'OnVisibleDelegate' in Excalibur, 'FunctionDelegateRef' in Roboto.<br/>
		/// Flags: none in Excalibur, Roboto.<br/>
		/// Default: { TypeInfo: null } in Roboto.<br/>
		/// </remarks>
		OnVisibleUnion OnVisible
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Mesh: 'MeshBaseAsset' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IMeshBaseAsset? Mesh
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BoneOrPartCount: 'UInt32' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: 0 in Excalibur.<br/>
		/// </remarks>
		uint BoneOrPartCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RootModelType: 'MeshType' in Excalibur, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Roboto.<br/>
		/// Default: 0 in Excalibur, Roboto.<br/>
		/// </remarks>
		MeshType RootModelType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CullBoxHeightDecrease: 'Float32' in Excalibur, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Roboto.<br/>
		/// Default: 0.5 in Excalibur, Roboto.<br/>
		/// </remarks>
		float CullBoxHeightDecrease
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OwningBundleReference: 'BlueprintBundleReference' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// Default: { Parents: null, Settings: { Heap: { InitialSize: 0, HeapType: -644799530, AllowGrow: true }, BundleSettingsInfo: { GroupName: "", GroupIdentifier: 0 }, DynamicBundle: false }, Name: "", ContainsControllable: false } in Roboto.<br/>
		/// </remarks>
		IBlueprintBundleReference OwningBundleReference
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PartTransforms: 'Vec[]' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IList<IVec> PartTransforms
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PartCount: 'UInt32' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Roboto.<br/>
		/// Default: 0 in Roboto.<br/>
		/// </remarks>
		uint PartCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
