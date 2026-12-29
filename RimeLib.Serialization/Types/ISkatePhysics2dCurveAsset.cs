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
	/// SkatePhysics2dCurveAsset, declared in Dingo, Dingo_1.0.32.5.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5.<br/>
	/// </remarks>
	public interface ISkatePhysics2dCurveAsset :
		IAsset
	{
		/// <summary>
		/// The type of SkatePhysics2dCurveAsset.Slices, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;I_type_0x069d19d5&gt;: '_type_0x069d19d5[]' from Dingo.<br/>
		/// IList&lt;I_type_0xbbaca225&gt;: '_type_0xbbaca225[]' from Dingo_1.0.32.5.<br/>
		/// </remarks>
		public union SlicesUnion(IList<I_type_0x069d19d5>, IList<I_type_0xbbaca225>);

		/// <remarks>
		/// Slices: '_type_0x069d19d5[]' in Dingo, '_type_0xbbaca225[]' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		SlicesUnion Slices
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
