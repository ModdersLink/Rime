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
	/// InspectorEcsTestStruct, declared in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
	/// </remarks>
	public interface IInspectorEcsTestStruct
	{
		/// <remarks>
		/// Struct: 'InspectorEcsTestInnerStruct' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// Default: { String: "", EcsTestEnumArray: null, InspectorComponentEcsTestClass: null, IntArrayDefault: null, AssetReferenceArray: null, InspectorComponentEcsTestClassArray: null, Enum: 0, Int: 0, Color: { r: 255, g: 255, b: 255, a: 255 }, Bool: false } in Dingo, { AssetReferenceArray: null, EcsTestEnumArray: null, String: "", InspectorComponentEcsTestClassArray: null, IntArrayDefault: null, InspectorComponentEcsTestClass: null, Enum: 0, Int: 0, Color: { red: 255, green: 255, blue: 255, Alpha: 255 }, Bool: false } in Dingo_1.0.32.5, { InspectorComponentEcsTestClass: null, AssetReferenceArray: null, InspectorComponentEcsTestClassArray: null, String: "", Int: 0, Enum: 0, Color: { red: 255, green: 255, blue: 255, alpha: 255 }, Bool: false } in FC25, { BoxedValue: null, EcsTestEnumArray: null, InspectorComponentEcsTestClassArray: null, BoxedValueArray: null, InspectorComponentEcsTestClass: null, String: "", AssetReferenceArray: null, Enum: 0, Int: 0, Color: { red: 255, green: 255, blue: 255, alpha: 255 }, Bool: false } in FC26, Madden26, { BoxedValue: null, InspectorComponentEcsTestClassArray: null, AssetReferenceArray: null, BoxedValueArray: null, InspectorComponentEcsTestClass: null, String: "", EcsTestEnumArray: null, Int: 0, Enum: 0, Color: { red: 255, green: 255, blue: 255, Alpha: 255 }, Bool: false } in Glacier.<br/>
		/// </remarks>
		IInspectorEcsTestInnerStruct Struct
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
		/// EcsTestEnumArray: 'EcsTestEnumType[]' in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// </remarks>
		IList<EcsTestEnumType> EcsTestEnumArray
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
		/// String: 'CString' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, LayoutImmutable in FC25.<br/>
		/// Default: "" in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// </remarks>
		string String
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EcsEntityHandle: 'EcsEntityHandle' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// Default: { State: 0 } in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// </remarks>
		IEcsEntityHandle EcsEntityHandle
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
		/// Enum: 'EcsTestEnumType' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// </remarks>
		EcsTestEnumType Enum
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Int: 'Int32' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// </remarks>
		int Int
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Bool: 'Boolean' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25.<br/>
		/// Default: false in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// </remarks>
		bool Bool
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
