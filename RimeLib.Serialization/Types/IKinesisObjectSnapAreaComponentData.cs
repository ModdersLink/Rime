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
	/// KinesisObjectSnapAreaComponentData, declared in Beyond.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond.<br/>
	/// </remarks>
	public interface IKinesisObjectSnapAreaComponentData :
		IGameComponentData
	{
		/// <remarks>
		/// KinesisObjectSnapTag: 'KinesisObjectSnapTag' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// Default: { Name: "", Hash: 0 } in Beyond.<br/>
		/// </remarks>
		IKinesisObjectSnapTag KinesisObjectSnapTag
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ObjectSnappingTimeline: 'BWTimelineBase' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IBWTimelineBase? ObjectSnappingTimeline
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CanRemovePowerCell: 'Boolean' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: true in Beyond.<br/>
		/// </remarks>
		bool CanRemovePowerCell
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
