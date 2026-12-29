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
	/// UIWaveAnnouncementEvent, declared in Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Whiteshark.<br/>
	/// </remarks>
	public interface IUIWaveAnnouncementEvent :
		IUIGameEvent
	{
		/// <remarks>
		/// WaveNumber: 'Int32' in Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Whiteshark.<br/>
		/// Default: 0 in Whiteshark.<br/>
		/// </remarks>
		int WaveNumber
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Subtitle: 'CString' in Whiteshark.<br/>
		/// Flags: LayoutImmutable in Whiteshark.<br/>
		/// Default: "" in Whiteshark.<br/>
		/// </remarks>
		string Subtitle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
