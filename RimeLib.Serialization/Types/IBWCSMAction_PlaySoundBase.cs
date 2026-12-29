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
	/// BWCSMAction_PlaySoundBase, declared in Beyond, DAI, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, DAI, Morrison.<br/>
	/// Default of BWCSMAction.ExecutionRealm: 0 in Beyond, Morrison.<br/>
	/// Default of BWCSMAction.SuppressClientServerDeSyncWarning: true in Beyond.<br/>
	/// </remarks>
	public interface IBWCSMAction_PlaySoundBase :
		IBWCSMAction,
		IBWCSMPresentationAction
	{
		/// <remarks>
		/// Transform: 'TransformProvider' in Beyond, DAI, Morrison.<br/>
		/// Flags: none in Beyond, DAI, Morrison.<br/>
		/// </remarks>
		ITransformProvider? Transform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FilterId: 'Int32' in Beyond, DAI, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, DAI, Morrison.<br/>
		/// Default: -1 in Beyond, DAI, Morrison.<br/>
		/// </remarks>
		int FilterId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StopActionWhenSoundIsDone: 'Boolean' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: true in Beyond.<br/>
		/// </remarks>
		bool StopActionWhenSoundIsDone
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FireDefaultStopEvent: 'Boolean' in Beyond, DAI, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, DAI, Morrison.<br/>
		/// Default: true in Beyond, Morrison, false in DAI.<br/>
		/// </remarks>
		bool FireDefaultStopEvent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StayAttached: 'Boolean' in Beyond, DAI, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, DAI, Morrison.<br/>
		/// Default: true in Beyond, Morrison, false in DAI.<br/>
		/// </remarks>
		bool StayAttached
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AttachToTimelineTransform: 'Boolean' in Beyond, DAI, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, DAI, Morrison.<br/>
		/// Default: false in Beyond, DAI, Morrison.<br/>
		/// </remarks>
		bool AttachToTimelineTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FireDefaultStartEvent: 'Boolean' in Beyond, DAI, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, DAI, Morrison.<br/>
		/// Default: true in Beyond, Morrison, false in DAI.<br/>
		/// </remarks>
		bool FireDefaultStartEvent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AttachToId: 'Int32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 0 in DAI.<br/>
		/// </remarks>
		int AttachToId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
