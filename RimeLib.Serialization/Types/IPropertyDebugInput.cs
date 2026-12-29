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
	/// PropertyDebugInput, declared in Casablanca, Excalibur, Glacier, Incom, Kingston, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Casablanca, Excalibur, Glacier, Incom, Kingston, Walrus, Whiteshark.<br/>
	/// </remarks>
	public interface IPropertyDebugInput
	{
		/// <summary>
		/// The type of PropertyDebugInput.TypeClass, which differs between games.
		/// </summary>
		/// <remarks>
		/// PropertyDebugTypeClass: 'PropertyDebugTypeClass' from Casablanca, Incom, Walrus, Whiteshark.<br/>
		/// PropertyDebugExTypeClass: 'PropertyDebugExTypeClass' from Excalibur.<br/>
		/// </remarks>
		public union TypeClassUnion(PropertyDebugTypeClass, PropertyDebugExTypeClass);

		/// <remarks>
		/// Name: 'CString' in Casablanca, Excalibur, Glacier, Incom, Kingston, Walrus, Whiteshark.<br/>
		/// Flags: LayoutImmutable in Casablanca, Excalibur, Incom, Kingston, Walrus, Whiteshark, none in Glacier.<br/>
		/// Default: "" in Casablanca, Excalibur, Glacier, Incom, Kingston, Walrus, Whiteshark.<br/>
		/// </remarks>
		string Name
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NameInternal: 'CString' in Casablanca, Excalibur, Glacier, Incom, Kingston, Walrus, Whiteshark.<br/>
		/// Flags: LayoutImmutable in Casablanca, Excalibur, Incom, Kingston, Walrus, Whiteshark, none in Glacier.<br/>
		/// Default: "" in Casablanca, Excalibur, Glacier, Incom, Kingston, Walrus, Whiteshark.<br/>
		/// </remarks>
		string NameInternal
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NameHash: 'UInt32' in Casablanca, Excalibur, Incom, Kingston, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Excalibur, Incom, Kingston, Walrus, Whiteshark.<br/>
		/// Default: 0 in Casablanca, Excalibur, Incom, Kingston, Walrus, Whiteshark.<br/>
		/// </remarks>
		uint NameHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TypeName: 'CString' in Casablanca, Excalibur, Incom, Walrus, Whiteshark.<br/>
		/// Flags: LayoutImmutable in Casablanca, Excalibur, Incom, Walrus, Whiteshark.<br/>
		/// Default: "" in Casablanca, Excalibur, Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		string TypeName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TypeClass: 'PropertyDebugTypeClass' in Casablanca, Incom, Walrus, Whiteshark, 'PropertyDebugExTypeClass' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Excalibur, Incom, Walrus, Whiteshark.<br/>
		/// Default: 0 in Casablanca, Excalibur, Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		TypeClassUnion TypeClass
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TypeNameHash: 'UInt32' in Casablanca, Incom, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Walrus, Whiteshark.<br/>
		/// Default: 0 in Casablanca, Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		uint TypeNameHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Index: 'Int32' in Casablanca, Excalibur, Incom, Kingston, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Excalibur, Incom, Kingston, Walrus, Whiteshark.<br/>
		/// Default: 0 in Casablanca, Excalibur, Incom, Kingston, Walrus, Whiteshark.<br/>
		/// </remarks>
		int Index
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnumTypeTypeInfoRef: 'TypeInfoRef' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// Default: { Asset: null, TypeInfo: null } in Excalibur.<br/>
		/// </remarks>
		ITypeInfoRef EnumTypeTypeInfoRef
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Color: 'Vec3' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { X: 1.0, Y: 1.0, Z: 1.0 } in Glacier.<br/>
		/// </remarks>
		IVec3 Color
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ConnectionName: 'CString' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: "" in Glacier.<br/>
		/// </remarks>
		string ConnectionName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GraphMaxValue: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 1.0 in Glacier.<br/>
		/// </remarks>
		float GraphMaxValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GraphMaxValueCount: 'UInt32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 20 in Glacier.<br/>
		/// </remarks>
		uint GraphMaxValueCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GraphMinValue: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0.0 in Glacier.<br/>
		/// </remarks>
		float GraphMinValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DrawGraph: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: false in Glacier.<br/>
		/// </remarks>
		bool DrawGraph
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TypeRef: 'TypeInfoRef' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// Default: { Asset: null, TypeInfo: null } in Kingston.<br/>
		/// </remarks>
		ITypeInfoRef TypeRef
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
