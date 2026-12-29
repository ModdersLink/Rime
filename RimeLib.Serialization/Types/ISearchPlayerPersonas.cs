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
	/// SearchPlayerPersonas, declared in Dingo, Dingo_1.0.32.5.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Dingo, Dingo_1.0.32.5.<br/>
	/// </remarks>
	public interface ISearchPlayerPersonas
	{
		/// <summary>
		/// The type of SearchPlayerPersonas.PlayerPersonas, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;I_type_0xb0f00bbe&gt;: '_type_0xb0f00bbe[]' from Dingo.<br/>
		/// IList&lt;I_type_0xd0890329&gt;: '_type_0xd0890329[]' from Dingo_1.0.32.5.<br/>
		/// </remarks>
		public union PlayerPersonasUnion(IList<I_type_0xb0f00bbe>, IList<I_type_0xd0890329>);

		/// <remarks>
		/// PlayerPersonas: '_type_0xb0f00bbe[]' in Dingo, '_type_0xd0890329[]' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		PlayerPersonasUnion PlayerPersonas
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
