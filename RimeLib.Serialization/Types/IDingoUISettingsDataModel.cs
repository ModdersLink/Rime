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
	/// DingoUISettingsDataModel, declared in Dingo, Dingo_1.0.32.5.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Dingo, Dingo_1.0.32.5.<br/>
	/// </remarks>
	public interface IDingoUISettingsDataModel
	{
		/// <summary>
		/// The type of DingoUISettingsDataModel.Categories, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;I_type_0xa2da633a&gt;: '_type_0xa2da633a[]' from Dingo.<br/>
		/// IList&lt;I_type_0x8fbd21b1&gt;: '_type_0x8fbd21b1[]' from Dingo_1.0.32.5.<br/>
		/// </remarks>
		public union CategoriesUnion(IList<I_type_0xa2da633a>, IList<I_type_0x8fbd21b1>);

		/// <remarks>
		/// AllSettings: 'DataModelReference[]' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		IList<IDataModelReference> AllSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Categories: '_type_0xa2da633a[]' in Dingo, '_type_0x8fbd21b1[]' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		CategoriesUnion Categories
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
