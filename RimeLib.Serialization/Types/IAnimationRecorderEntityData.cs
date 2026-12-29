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
	/// AnimationRecorderEntityData, declared in NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in NFS12.<br/>
	/// </remarks>
	public interface IAnimationRecorderEntityData :
		IGameEntityData
	{
		/// <remarks>
		/// FolderName: 'CString' in NFS12.<br/>
		/// Flags: LayoutImmutable in NFS12.<br/>
		/// Default: "AnimationRecorderEntity" in NFS12.<br/>
		/// </remarks>
		string FolderName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StartStopButton: 'InputDevicePadButtons' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// Default: 16 in NFS12.<br/>
		/// </remarks>
		InputDevicePadButtons StartStopButton
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AppendDate: 'Boolean' in NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12.<br/>
		/// Default: true in NFS12.<br/>
		/// </remarks>
		bool AppendDate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
