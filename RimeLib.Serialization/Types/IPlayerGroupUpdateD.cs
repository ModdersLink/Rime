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
	/// PlayerGroupUpdateD, declared in Dingo, Dingo_1.0.32.5.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Dingo, Dingo_1.0.32.5.<br/>
	/// </remarks>
	public interface IPlayerGroupUpdateD
	{
		/// <summary>
		/// The type of PlayerGroupUpdateD.Group, which differs between games.
		/// </summary>
		/// <remarks>
		/// I_type_0x7dea376f: '_type_0x7dea376f' from Dingo.<br/>
		/// I_type_0xbb444689: '_type_0xbb444689' from Dingo_1.0.32.5.<br/>
		/// </remarks>
		public union GroupUnion(I_type_0x7dea376f, I_type_0xbb444689);

		/// <remarks>
		/// Group: '_type_0x7dea376f' in Dingo, '_type_0xbb444689' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: { GroupId: 0, Members: null, Attributes: null } in Dingo, { Members: null, GroupId: 0, Attributes: null } in Dingo_1.0.32.5.<br/>
		/// </remarks>
		GroupUnion Group
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
