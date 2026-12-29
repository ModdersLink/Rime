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
	/// ListElementData, declared in Incom, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom, Walrus, Whiteshark.<br/>
	/// </remarks>
	public interface IListElementData :
		IWSUIElementEntityData
	{
		/// <summary>
		/// The type of ListElementData.SoundStyle, which differs between games.
		/// </summary>
		/// <remarks>
		/// IWSUISoundStyle?: 'WSUISoundStyle' from Incom, Walrus.<br/>
		/// IWSUIListSoundStyle?: 'WSUIListSoundStyle' from Whiteshark.<br/>
		/// </remarks>
		public union SoundStyleUnion(IWSUISoundStyle?, IWSUIListSoundStyle?);

		/// <remarks>
		/// CellTemplate: 'UIWidgetBlueprint' in Incom, Walrus.<br/>
		/// Flags: none in Incom, Walrus.<br/>
		/// </remarks>
		IUIWidgetBlueprint? CellTemplate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SoundStyle: 'WSUISoundStyle' in Incom, Walrus, 'WSUIListSoundStyle' in Whiteshark.<br/>
		/// Flags: none in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		SoundStyleUnion SoundStyle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SilentMouseActivation: 'Boolean' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// </remarks>
		bool SilentMouseActivation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WrapSelection: 'Boolean' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// </remarks>
		bool WrapSelection
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DataInput: 'DataContainer' in Whiteshark.<br/>
		/// Flags: none in Whiteshark.<br/>
		/// </remarks>
		IDataContainer? DataInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DataSize: 'Int32' in Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Whiteshark.<br/>
		/// Default: 0 in Whiteshark.<br/>
		/// </remarks>
		int DataSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
