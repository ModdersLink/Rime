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
	/// InspectorTestComponent, declared in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
	/// </remarks>
	public interface IInspectorTestComponent :
		IEcsComponent
	{
		/// <remarks>
		/// SplittableByAttributeStruct: 'InspectorEcsSplittbaleTestStruct' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// Default: { Struct: { AssetReferenceArray: null, IntArrayDefault: null, EcsEntityHandleArray: null, InspectorComponentEcsTestClass: null, EcsTestEnumArray: null, String: "", EcsEntityHandle: { State: 0 }, InspectorComponentEcsTestClassArray: null, Enum: 0, Int: 0, Color: { r: 255, g: 255, b: 255, a: 255 }, Bool: false }, AssetReferenceArray: null, IntArray: null, EcsTestEnumArray: null, EcsEntityHandleArray: null, IntArrayDefault: null, InspectorComponentEcsTestClass: null, String: "", EcsEntityHandle: { State: 0 }, InspectorComponentEcsTestClassArray: null, Enum: 0, Int: 0, Bool: false } in Dingo, { Struct: { InspectorComponentEcsTestClassArray: null, IntArrayDefault: null, EcsEntityHandleArray: null, AssetReferenceArray: null, EcsTestEnumArray: null, EcsEntityHandle: { State: 0 }, String: "", InspectorComponentEcsTestClass: null, Enum: 0, Int: 0, Color: { red: 255, green: 255, blue: 255, Alpha: 255 }, Bool: false }, String: "", EcsEntityHandleArray: null, EcsTestEnumArray: null, AssetReferenceArray: null, EcsEntityHandle: { State: 0 }, IntArrayDefault: null, InspectorComponentEcsTestClassArray: null, IntArray: null, InspectorComponentEcsTestClass: null, Enum: 0, Int: 0, Bool: false } in Dingo_1.0.32.5, { Struct: { AssetReferenceArray: null, InspectorComponentEcsTestClass: null, EcsEntityHandleArray: null, InspectorComponentEcsTestClassArray: null, EcsEntityHandle: { State: 0 }, String: "", EcsTestEnumArray: null, Int: 0, Enum: 0, Color: { red: 255, green: 255, blue: 255, Alpha: 255 }, Bool: false }, InspectorComponentEcsTestClassArray: null, AssetReferenceArray: null, InspectorComponentEcsTestClass: null, String: "", EcsEntityHandleArray: null, EcsEntityHandle: { State: 0 }, IntArray: null, EcsTestEnumArray: null, Int: 0, Enum: 0, Bool: false } in Glacier.<br/>
		/// </remarks>
		IInspectorEcsSplittbaleTestStruct SplittableByAttributeStruct
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Vec3: 'Vec3' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | Homogeneous | LayoutImmutable in FC25.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Dingo, { X: 0.0, Y: 0.0, Z: 0.0 } in Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		IVec3 Vec3
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SplittableByFieldStruct: 'InspectorEcsTestStruct' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// Default: { Struct: { String: "", EcsTestEnumArray: null, InspectorComponentEcsTestClass: null, IntArrayDefault: null, AssetReferenceArray: null, InspectorComponentEcsTestClassArray: null, Enum: 0, Int: 0, Color: { r: 255, g: 255, b: 255, a: 255 }, Bool: false }, AssetReferenceArray: null, EcsTestEnumArray: null, EcsEntityHandleArray: null, IntArray: null, InspectorComponentEcsTestClass: null, String: "", EcsEntityHandle: { State: 0 }, InspectorComponentEcsTestClassArray: null, Enum: 0, Int: 0, Bool: false } in Dingo, { Struct: { AssetReferenceArray: null, EcsTestEnumArray: null, String: "", InspectorComponentEcsTestClassArray: null, IntArrayDefault: null, InspectorComponentEcsTestClass: null, Enum: 0, Int: 0, Color: { red: 255, green: 255, blue: 255, Alpha: 255 }, Bool: false }, InspectorComponentEcsTestClassArray: null, EcsTestEnumArray: null, EcsEntityHandleArray: null, AssetReferenceArray: null, EcsEntityHandle: { State: 0 }, IntArray: null, String: "", InspectorComponentEcsTestClass: null, Enum: 0, Int: 0, Bool: false } in Dingo_1.0.32.5, { Struct: { BoxedValue: null, InspectorComponentEcsTestClassArray: null, AssetReferenceArray: null, BoxedValueArray: null, InspectorComponentEcsTestClass: null, String: "", EcsTestEnumArray: null, Int: 0, Enum: 0, Color: { red: 255, green: 255, blue: 255, Alpha: 255 }, Bool: false }, InspectorComponentEcsTestClassArray: null, AssetReferenceArray: null, InspectorComponentEcsTestClass: null, String: "", EcsEntityHandleArray: null, EcsEntityHandle: { State: 0 }, IntArray: null, EcsTestEnumArray: null, Int: 0, Enum: 0, Bool: false } in Glacier.<br/>
		/// </remarks>
		IInspectorEcsTestStruct SplittableByFieldStruct
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xe80655f5: 'InspectorEcsSplittbaleTestStruct[]' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IList<IInspectorEcsSplittbaleTestStruct> _field_0xe80655f5
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AssetReferenceArray: 'Asset[]' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// </remarks>
		IList<IAsset?> AssetReferenceArray
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xdc25d63c: 'CString[]' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IList<string> _field_0xdc25d63c
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IntArray: 'Int32[]' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// </remarks>
		IList<int> IntArray
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InspectorComponentEcsTestClass: 'InspectorComponentEcsTestClass' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// </remarks>
		IInspectorComponentEcsTestClass? InspectorComponentEcsTestClass
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xbc70e389: 'InspectorEcsSplittbaleTestStruct[]' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IList<IInspectorEcsSplittbaleTestStruct> _field_0xbc70e389
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// String: 'CString' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, LayoutImmutable in FC25.<br/>
		/// Default: "" in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		string String
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AssetReference: 'Asset' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// </remarks>
		IAsset? AssetReference
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xb5d147e5: 'CString[]' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IList<string> _field_0xb5d147e5
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EcsTestEnumArray: 'EcsTestEnumType[]' in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// </remarks>
		IList<EcsTestEnumType> EcsTestEnumArray
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EcsEntityHandle: 'EcsEntityHandle' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// Default: { State: 0 } in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		IEcsEntityHandle EcsEntityHandle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IntArrayDefault: 'Int32[]' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// </remarks>
		IList<int> IntArrayDefault
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EcsEntityHandleArray: 'EcsEntityHandle[]' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// </remarks>
		IList<IEcsEntityHandle> EcsEntityHandleArray
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InspectorComponentEcsTestClassArray: 'InspectorComponentEcsTestClass[]' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// </remarks>
		IList<IInspectorComponentEcsTestClass?> InspectorComponentEcsTestClassArray
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Int: 'Int32' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		int Int
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Enum: 'EcsTestEnumType' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		EcsTestEnumType Enum
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Float: 'Float32' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25.<br/>
		/// Default: 0.0 in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		float Float
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xb1ba9d15: 'Float32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 0.0 in Dingo.<br/>
		/// </remarks>
		float _field_0xb1ba9d15
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xe579cab0: 'Int32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 0 in Dingo.<br/>
		/// </remarks>
		int _field_0xe579cab0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Color: 'Color32' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | Homogeneous | LayoutImmutable in FC25.<br/>
		/// Default: { r: 255, g: 255, b: 255, a: 255 } in Dingo, { red: 255, green: 255, blue: 255, Alpha: 255 } in Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		IColor32 Color
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Bool: 'Boolean' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25.<br/>
		/// Default: false in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		bool Bool
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StringArrayDefault: 'CString[]' in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// Flags: none in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// </remarks>
		IList<string> StringArrayDefault
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StringArray: 'CString[]' in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// Flags: none in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// </remarks>
		IList<string> StringArray
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SplittableByAttributeStructArrayDefault: 'InspectorEcsSplittbaleTestStruct[]' in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// Flags: none in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// </remarks>
		IList<IInspectorEcsSplittbaleTestStruct> SplittableByAttributeStructArrayDefault
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SplittableByAttributeStructArray: 'InspectorEcsSplittbaleTestStruct[]' in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// Flags: none in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// </remarks>
		IList<IInspectorEcsSplittbaleTestStruct> SplittableByAttributeStructArray
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xc10c0af6: 'Float32' in Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5.<br/>
		/// Default: 0.0 in Dingo_1.0.32.5.<br/>
		/// </remarks>
		float _field_0xc10c0af6
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xa4241f5d: 'Int32' in Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5.<br/>
		/// Default: 0 in Dingo_1.0.32.5.<br/>
		/// </remarks>
		int _field_0xa4241f5d
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BoxedValue: 'BoxedValueRef' in FC26, Glacier, Madden26.<br/>
		/// Flags: none in FC26, Glacier, Madden26.<br/>
		/// </remarks>
		BoxedValueRef BoxedValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BoxedValueArray: 'BoxedValueRef[]' in FC26, Glacier, Madden26.<br/>
		/// Flags: none in FC26, Glacier, Madden26.<br/>
		/// </remarks>
		IList<BoxedValueRef> BoxedValueArray
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
