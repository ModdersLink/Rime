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
	/// StyledPropertyOverride, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in FC25, FC26.<br/>
	/// </remarks>
	public interface IStyledPropertyOverride
	{
		/// <summary>
		/// The type of StyledPropertyOverride.ComponentType, which differs between games.
		/// </summary>
		/// <remarks>
		/// TypeRef: 'TypeRef' from FC25.<br/>
		/// ITypeInfoRef: 'TypeInfoRef' from FC26.<br/>
		/// </remarks>
		public union ComponentTypeUnion(TypeRef, ITypeInfoRef);

		/// <remarks>
		/// ComponentType: 'TypeRef' in FC25, 'TypeInfoRef' in FC26.<br/>
		/// Flags: LayoutImmutable in FC25, none in FC26.<br/>
		/// Default: { Asset: null, TypeInfo: null } in FC26.<br/>
		/// </remarks>
		ComponentTypeUnion ComponentType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PropertyIdentifier: 'UInt32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0 in FC26.<br/>
		/// </remarks>
		uint PropertyIdentifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
