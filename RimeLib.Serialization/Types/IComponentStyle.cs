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
	/// ComponentStyle, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26.<br/>
	/// </remarks>
	public interface IComponentStyle :
		IDataContainerPolicyAsset
	{
		/// <summary>
		/// The type of ComponentStyle.ComponentType, which differs between games.
		/// </summary>
		/// <remarks>
		/// TypeRef: 'TypeRef' from FC25.<br/>
		/// ITypeInfoRef: 'TypeInfoRef' from FC26.<br/>
		/// </remarks>
		public union ComponentTypeUnion(TypeRef, ITypeInfoRef);

		/// <remarks>
		/// StyledProperties: 'StyledProperty[]' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IList<IStyledProperty?> StyledProperties
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ParentStyle: 'ComponentStyle' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IComponentStyle? ParentStyle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StyledComponentClassInfo: 'ClassInfoAsset' in FC25.<br/>
		/// Flags: none in FC25.<br/>
		/// </remarks>
		IClassInfoAsset? StyledComponentClassInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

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
	}
}
