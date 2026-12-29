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
	/// VoclContextData, declared in Dingo, Dingo_1.0.32.5.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5.<br/>
	/// </remarks>
	public interface IVoclContextData :
		IVoclLogicData
	{
		/// <summary>
		/// The type of VoclContextData.ParameterMappings, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;I_type_0x7028a01b?&gt;: '_type_0x7028a01b[]' from Dingo.<br/>
		/// IList&lt;I_type_0xcdcfe052?&gt;: '_type_0xcdcfe052[]' from Dingo_1.0.32.5.<br/>
		/// </remarks>
		public union ParameterMappingsUnion(IList<I_type_0x7028a01b?>, IList<I_type_0xcdcfe052?>);

		/// <remarks>
		/// ParameterMappings: '_type_0x7028a01b[]' in Dingo, '_type_0xcdcfe052[]' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		ParameterMappingsUnion ParameterMappings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Category: 'VOCategory' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		IVOCategory? Category
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
