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
	/// PostControllerTagCollectionAsset, declared in Dingo, Dingo_1.0.32.5, FC25, FC26, Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5, FC25, FC26, Madden25, Madden26.<br/>
	/// </remarks>
	public interface IPostControllerTagCollectionAsset :
		ITagCollectionAsset
	{
		/// <remarks>
		/// HasExitTags: 'Boolean' in Dingo, Dingo_1.0.32.5, FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Madden26, Blittable | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: false in Dingo, Dingo_1.0.32.5, FC25, FC26, Madden25, Madden26.<br/>
		/// </remarks>
		bool HasExitTags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MonitoredTags: 'MonitoredTag[]' in Madden25.<br/>
		/// Flags: none in Madden25.<br/>
		/// </remarks>
		IList<IMonitoredTag?> MonitoredTags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
