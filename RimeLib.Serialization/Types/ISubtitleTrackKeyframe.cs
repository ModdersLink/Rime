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
	/// SubtitleTrackKeyframe, declared in Incom, Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom, Madden25, Madden26.<br/>
	/// </remarks>
	public interface ISubtitleTrackKeyframe :
		IDataContainer
	{
		/// <remarks>
		/// Time: 'Float32' in Incom, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Incom, Madden25, Madden26.<br/>
		/// </remarks>
		float Time
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Length: 'Float32' in Incom, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Incom, 2.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float Length
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StringId: 'CString' in Incom.<br/>
		/// Flags: LayoutImmutable in Incom.<br/>
		/// Default: "" in Incom.<br/>
		/// </remarks>
		string StringId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SubtitleText: 'CString' in Madden25, Madden26.<br/>
		/// Flags: LayoutImmutable in Madden25, none in Madden26.<br/>
		/// Default: "" in Madden25, Madden26.<br/>
		/// </remarks>
		string SubtitleText
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SignalName: 'CString' in Madden25, Madden26.<br/>
		/// Flags: LayoutImmutable in Madden25, none in Madden26.<br/>
		/// Default: "" in Madden25, Madden26.<br/>
		/// </remarks>
		string SignalName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
