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
	/// SkatePhysicsGrindSpline, declared in Dingo, Dingo_1.0.32.5.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5.<br/>
	/// </remarks>
	public interface ISkatePhysicsGrindSpline :
		IDataContainer
	{
		/// <summary>
		/// The type of SkatePhysicsGrindSpline.Segments, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;I_type_0x65171f12?&gt;: '_type_0x65171f12[]' from Dingo.<br/>
		/// IList&lt;I_type_0xd2d17e85?&gt;: '_type_0xd2d17e85[]' from Dingo_1.0.32.5.<br/>
		/// </remarks>
		public union SegmentsUnion(IList<I_type_0x65171f12?>, IList<I_type_0xd2d17e85?>);

		/// <remarks>
		/// Segments: '_type_0x65171f12[]' in Dingo, '_type_0xd2d17e85[]' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		SegmentsUnion Segments
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
