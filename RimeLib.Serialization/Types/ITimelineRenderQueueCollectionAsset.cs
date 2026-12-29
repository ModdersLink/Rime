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
	/// TimelineRenderQueueCollectionAsset, declared in Dingo, Dingo_1.0.32.5, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5, FC26.<br/>
	/// </remarks>
	public interface ITimelineRenderQueueCollectionAsset :
		IAsset
	{
		/// <remarks>
		/// RenderQueues: 'TimelineRenderQueueAsset[]' in Dingo, Dingo_1.0.32.5, FC26.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC26.<br/>
		/// </remarks>
		IList<ITimelineRenderQueueAsset?> RenderQueues
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
