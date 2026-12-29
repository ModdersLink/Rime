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
	/// ProxyPropertyTestComponent, declared in Dingo, Dingo_1.0.32.5.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5.<br/>
	/// </remarks>
	public interface IProxyPropertyTestComponent :
		IEcsComponent
	{
		/// <summary>
		/// The type of ProxyPropertyTestComponent.PosStruct, which differs between games.
		/// </summary>
		/// <remarks>
		/// I_type_0x9331c04d: '_type_0x9331c04d' from Dingo.<br/>
		/// I_type_0x6342d8e6: '_type_0x6342d8e6' from Dingo_1.0.32.5.<br/>
		/// </remarks>
		public union PosStructUnion(I_type_0x9331c04d, I_type_0x6342d8e6);

		/// <remarks>
		/// C: 'Int32' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		int C
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x59aa0597: '_type_0x8747bd23' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// Default: { InnerStruct: { _field_0xbef8c514: null, _field_0x3031cfc8: null, _field_0xaa537330: null }, _field_0x3031cfc8: null, _field_0xbef8c514: null, _field_0xaa537330: null } in Dingo.<br/>
		/// </remarks>
		I_type_0x8747bd23 _field_0x59aa0597
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StructVal: 'ProxyPropertyTestStruct' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: { Unit: "m", InnerStruct: { _field_0xe7e413c5: 0, _field_0x01f58320: 0 }, _field_0x01f58320: 0, _field_0xe7e413c5: 0 } in Dingo, { Unit: "m", InnerStruct: { A: 0, B: 0 }, B: 0, A: 0 } in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IProxyPropertyTestStruct StructVal
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Transform: 'LinearTransform' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: { Right: { x: 1.0, y: 0.0, z: 0.0 }, Up: { x: 0.0, y: 1.0, z: 0.0 }, Forward: { x: 0.0, y: 0.0, z: 1.0 }, Trans: { x: 0.0, y: 0.0, z: 0.0 } } in Dingo, { Right: { X: 1.0, Y: 0.0, Z: 0.0 }, Up: { X: 0.0, Y: 1.0, Z: 0.0 }, Forward: { X: 0.0, Y: 0.0, Z: 1.0 }, Trans: { X: 0.0, Y: 0.0, Z: 0.0 } } in Dingo_1.0.32.5.<br/>
		/// </remarks>
		ILinearTransform Transform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExtendableStoragePrototype: 'EcsPropertyBagEdit' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: { Values: null, EditType: 0 } in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		IEcsPropertyBagEdit ExtendableStoragePrototype
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xbef8c514: 'ProxyPropertyTestAsset' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IProxyPropertyTestAsset? _field_0xbef8c514
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xaa537330: 'ProxyPropertyTestAsset' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IProxyPropertyTestAsset? _field_0xaa537330
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xe41f2094: 'ProxyPropertyTestAsset' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IProxyPropertyTestAsset? _field_0xe41f2094
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Unit: 'CString' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: "m" in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		string Unit
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x1d5b875f: 'ProxyPropertyTestAsset' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IProxyPropertyTestAsset? _field_0x1d5b875f
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xc977b390: 'ProxyPropertyTestAsset' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IProxyPropertyTestAsset? _field_0xc977b390
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x3031cfc8: 'ProxyPropertyTestAsset[]' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IList<IProxyPropertyTestAsset?> _field_0x3031cfc8
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x8e47301d: 'ProxyPropertyTestAsset' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IProxyPropertyTestAsset? _field_0x8e47301d
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xde884d5e: '_type_0x7eb22f77' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		I_type_0x7eb22f77? _field_0xde884d5e
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IntArray: 'Int32[]' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		IList<int> IntArray
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PosStruct: '_type_0x9331c04d' in Dingo, '_type_0x6342d8e6' in Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: { Pos: { x: 0.0, y: 0.0 }, Offset: { x: 0.0, y: 0.0 } } in Dingo, { Pos: { X: 0.0, Y: 0.0 }, Offset: { X: 0.0, Y: 0.0 } } in Dingo_1.0.32.5.<br/>
		/// </remarks>
		PosStructUnion PosStruct
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Offset: 'Vec2' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: { x: 0.0, y: 0.0 } in Dingo, { X: 0.0, Y: 0.0 } in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IVec2 Offset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PrimitiveVal: 'EcsProxyPropertyTestPrimitiveType' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: { _field_0xe7e413c5: 0, _field_0x01f58320: 0 } in Dingo, { A: 0, B: 0 } in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IEcsProxyPropertyTestPrimitiveType PrimitiveVal
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Pos: 'Vec2' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: { x: 0.0, y: 0.0 } in Dingo, { X: 0.0, Y: 0.0 } in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IVec2 Pos
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x01f58320: 'Int32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 0 in Dingo.<br/>
		/// </remarks>
		int _field_0x01f58320
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xe7e413c5: 'Int32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 0 in Dingo.<br/>
		/// </remarks>
		int _field_0xe7e413c5
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// z: 'Float32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 0.0 in Dingo.<br/>
		/// </remarks>
		float z
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xe356f1b8: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: true in Dingo.<br/>
		/// </remarks>
		bool _field_0xe356f1b8
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xa653b03f: '_type_0x6fff112d' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo_1.0.32.5.<br/>
		/// Default: { InnerStruct: { _field_0xfa70ee68: null, AssetVal: null, _field_0xdeeeea52: null }, _field_0xfa70ee68: null, _field_0xdeeeea52: null, AssetVal: null } in Dingo_1.0.32.5.<br/>
		/// </remarks>
		I_type_0x6fff112d _field_0xa653b03f
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xdeeeea52: 'ProxyPropertyTestAsset' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IProxyPropertyTestAsset? _field_0xdeeeea52
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AssetA: 'ProxyPropertyTestAsset' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IProxyPropertyTestAsset? AssetA
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AssetB: 'ProxyPropertyTestAsset' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IProxyPropertyTestAsset? AssetB
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AssetC: 'ProxyPropertyTestAsset' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IProxyPropertyTestAsset? AssetC
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x5c84a8e4: 'ProxyPropertyTestAsset' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IProxyPropertyTestAsset? _field_0x5c84a8e4
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AssetVal: 'ProxyPropertyTestAsset' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IProxyPropertyTestAsset? AssetVal
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xfa70ee68: 'ProxyPropertyTestAsset[]' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IList<IProxyPropertyTestAsset?> _field_0xfa70ee68
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xcd315e16: '_type_0xb6bec5a8' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo_1.0.32.5.<br/>
		/// </remarks>
		I_type_0xb6bec5a8? _field_0xcd315e16
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// B: 'Int32' in Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5.<br/>
		/// Default: 0 in Dingo_1.0.32.5.<br/>
		/// </remarks>
		int B
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// A: 'Int32' in Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5.<br/>
		/// Default: 0 in Dingo_1.0.32.5.<br/>
		/// </remarks>
		int A
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Z: 'Float32' in Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5.<br/>
		/// Default: 0.0 in Dingo_1.0.32.5.<br/>
		/// </remarks>
		float Z
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x5f3a9f66: 'Boolean' in Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5.<br/>
		/// Default: true in Dingo_1.0.32.5.<br/>
		/// </remarks>
		bool _field_0x5f3a9f66
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
