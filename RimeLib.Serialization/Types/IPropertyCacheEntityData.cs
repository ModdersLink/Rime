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
	/// PropertyCacheEntityData, declared in Beyond, Casablanca, Excalibur, Glacier, Incom, Kingston, Tunguska, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Casablanca, Excalibur, Glacier, Incom, Kingston, Tunguska, Walrus, Whiteshark.<br/>
	/// </remarks>
	public interface IPropertyCacheEntityData :
		IEntityData
	{
		/// <summary>
		/// The type of PropertyCacheEntityData.WrappedType, which differs between games.
		/// </summary>
		/// <remarks>
		/// PropertyDebugTypeClass: 'PropertyDebugTypeClass' from Beyond, Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// PropertyDebugExTypeClass: 'PropertyDebugExTypeClass' from Excalibur.<br/>
		/// </remarks>
		public union WrappedTypeUnion(PropertyDebugTypeClass, PropertyDebugExTypeClass);

		/// <remarks>
		/// WrappedTypeGuid: 'Guid' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: "00000000-0000-0000-0000-000000000000" in Beyond.<br/>
		/// </remarks>
		Guid WrappedTypeGuid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Realm: 'Realm' in Beyond, Casablanca, Excalibur, Glacier, Incom, Kingston, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Excalibur, Incom, Kingston, Tunguska, Walrus, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 0 in Beyond, Casablanca, Excalibur, Glacier, Incom, Kingston, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WrappedType: 'PropertyDebugTypeClass' in Beyond, Casablanca, Incom, Tunguska, Walrus, Whiteshark, 'PropertyDebugExTypeClass' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Excalibur, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: 0 in Beyond, Casablanca, Excalibur, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		WrappedTypeUnion WrappedType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LoadFirstValue: 'Boolean' in Beyond, Casablanca, Excalibur, Glacier, Incom, Kingston, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Excalibur, Incom, Kingston, Tunguska, Walrus, Whiteshark, Blittable in Glacier.<br/>
		/// Default: false in Beyond, Casablanca, Excalibur, Glacier, Incom, Kingston, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool LoadFirstValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WrappedTypeHash: 'UInt32' in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: 0 in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		uint WrappedTypeHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TypeRef: 'TypeInfoRef' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// Default: { TypeInfo: null, Asset: null } in Glacier, { Asset: null, TypeInfo: null } in Kingston.<br/>
		/// </remarks>
		ITypeInfoRef TypeRef
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
