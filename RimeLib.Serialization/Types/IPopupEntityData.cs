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
	/// PopupEntityData, declared in Incom, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom, Walrus, Whiteshark.<br/>
	/// </remarks>
	public interface IPopupEntityData :
		ILogicReferenceObjectData
	{
		/// <summary>
		/// The type of PopupEntityData.SoundStyle, which differs between games.
		/// </summary>
		/// <remarks>
		/// IWSUISoundStyle?: 'WSUISoundStyle' from Incom, Walrus.<br/>
		/// IWSUIPopupSoundStyle?: 'WSUIPopupSoundStyle' from Whiteshark.<br/>
		/// </remarks>
		public union SoundStyleUnion(IWSUISoundStyle?, IWSUIPopupSoundStyle?);

		/// <remarks>
		/// SoundStyle: 'WSUISoundStyle' in Incom, Walrus, 'WSUIPopupSoundStyle' in Whiteshark.<br/>
		/// Flags: none in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		SoundStyleUnion SoundStyle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Priority: 'PopupPriority' in Incom, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus, Whiteshark.<br/>
		/// Default: 2 in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		PopupPriority Priority
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShouldPauseWhenActive: 'Boolean' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: true in Incom, Walrus.<br/>
		/// </remarks>
		bool ShouldPauseWhenActive
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
