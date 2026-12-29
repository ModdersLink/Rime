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
	/// TutorialDataProviderData, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface ITutorialDataProviderData :
		IEntityData
	{
		/// <remarks>
		/// SourceList: 'TutorialList' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		ITutorialList? SourceList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NewIconRef: 'UITextureRef' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// Default: { TextureId: "" } in Contact.<br/>
		/// </remarks>
		IUITextureRef NewIconRef
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SelectedEntry: 'TutorialUIEntry' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		ITutorialUIEntry? SelectedEntry
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProcessFlags: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool ProcessFlags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
