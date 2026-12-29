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
	/// ScatterContentStreamingVolume, declared in Contact, DAI.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Contact, DAI.<br/>
	/// </remarks>
	public interface IScatterContentStreamingVolume
	{
		/// <remarks>
		/// Points: 'Vec2[]' in Contact, DAI.<br/>
		/// Flags: none in Contact, DAI.<br/>
		/// </remarks>
		IList<IVec2> Points
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsExclusionVolume: 'Boolean' in Contact, DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI.<br/>
		/// Default: false in Contact, DAI.<br/>
		/// </remarks>
		bool IsExclusionVolume
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
