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
	/// CorrectedChannelChange, declared in Incom, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | Homogeneous | ValueType in Incom, Walrus.<br/>
	/// </remarks>
	public interface ICorrectedChannelChange
	{
		/// <remarks>
		/// Common: 'CorrectedChannelChangeCommon' in Incom, Walrus.<br/>
		/// Flags: Blittable | Homogeneous in Incom, Walrus.<br/>
		/// Default: { TickToApply: 0, Length: 0, Hash: 0 } in Incom, Walrus.<br/>
		/// </remarks>
		ICorrectedChannelChangeCommon Common
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
