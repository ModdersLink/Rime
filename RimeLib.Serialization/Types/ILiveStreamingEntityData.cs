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
	/// LiveStreamingEntityData, declared in Incom, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom, Walrus, Whiteshark.<br/>
	/// </remarks>
	public interface ILiveStreamingEntityData :
		IEntityData
	{
		/// <remarks>
		/// InteractiveSessionDescription: 'CString' in Incom, Walrus, Whiteshark.<br/>
		/// Flags: LayoutImmutable in Incom, Walrus, Whiteshark.<br/>
		/// Default: "" in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		string InteractiveSessionDescription
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Commands: 'LiveStreamingFeedbackAsset[]' in Incom, Walrus, Whiteshark.<br/>
		/// Flags: none in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		IList<ILiveStreamingFeedbackAsset?> Commands
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CountPropertyIds: 'Int32[]' in Incom, Walrus, Whiteshark.<br/>
		/// Flags: none in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		IList<int> CountPropertyIds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OnTriggeredEventIds: 'Int32[]' in Incom, Walrus, Whiteshark.<br/>
		/// Flags: none in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		IList<int> OnTriggeredEventIds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StreamDescription: 'CString' in Incom, Walrus, Whiteshark.<br/>
		/// Flags: LayoutImmutable in Incom, Walrus, Whiteshark.<br/>
		/// Default: "" in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		string StreamDescription
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinTriggerInterval: 'Float32' in Incom, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus, Whiteshark.<br/>
		/// Default: 1.0 in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		float MinTriggerInterval
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
