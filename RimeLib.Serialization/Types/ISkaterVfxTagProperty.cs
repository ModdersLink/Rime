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
	/// SkaterVfxTagProperty, declared in Dingo, Dingo_1.0.32.5.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5.<br/>
	/// </remarks>
	public interface ISkaterVfxTagProperty :
		IAsset
	{
		/// <summary>
		/// The type of SkaterVfxTagProperty.TagInfos, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;I_type_0xa6752082&gt;: '_type_0xa6752082[]' from Dingo.<br/>
		/// IList&lt;I_type_0x3729c903&gt;: '_type_0x3729c903[]' from Dingo_1.0.32.5.<br/>
		/// </remarks>
		public union TagInfosUnion(IList<I_type_0xa6752082>, IList<I_type_0x3729c903>);

		/// <remarks>
		/// TagInfos: '_type_0xa6752082[]' in Dingo, '_type_0x3729c903[]' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		TagInfosUnion TagInfos
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
