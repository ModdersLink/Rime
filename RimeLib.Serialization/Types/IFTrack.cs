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
	/// FTrack, declared in Dingo, Dingo_1.0.32.5.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Dingo, Dingo_1.0.32.5.<br/>
	/// </remarks>
	public interface IFTrack
	{
		/// <summary>
		/// The type of FTrack.track, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;I_type_0xf66eea62&gt;: '_type_0xf66eea62[]' from Dingo.<br/>
		/// IList&lt;I_type_0xa1b03960&gt;: '_type_0xa1b03960[]' from Dingo_1.0.32.5.<br/>
		/// </remarks>
		public union trackUnion(IList<I_type_0xf66eea62>, IList<I_type_0xa1b03960>);

		/// <remarks>
		/// track: '_type_0xf66eea62[]' in Dingo, '_type_0xa1b03960[]' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		trackUnion track
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
