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
	/// ItemTypeBlueprint, declared in Excalibur, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Excalibur, Roboto.<br/>
	/// </remarks>
	public interface IItemTypeBlueprint
	{
		/// <remarks>
		/// CategorizationTags: 'NFSItemTags' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// Default: { Tags: null, TagIds: null, HasBeenBuilt: false } in Excalibur.<br/>
		/// </remarks>
		INFSItemTags CategorizationTags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ValueType: 'TypeInfoRef' in Excalibur, Roboto.<br/>
		/// Flags: none in Excalibur, Roboto.<br/>
		/// Default: { Asset: null, TypeInfo: null } in Excalibur, { TypeInfo: null, Asset: null } in Roboto.<br/>
		/// </remarks>
		ITypeInfoRef ValueType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ItemBlueprint: 'Blueprint' in Excalibur, Roboto.<br/>
		/// Flags: none in Excalibur, Roboto.<br/>
		/// </remarks>
		IBlueprint? ItemBlueprint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
