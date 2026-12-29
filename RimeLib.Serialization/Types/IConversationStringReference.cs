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
	/// ConversationStringReference, declared in Contact, DAI.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Contact, DAI.<br/>
	/// </remarks>
	public interface IConversationStringReference
	{
		/// <remarks>
		/// String: 'LocalizedStringReference' in Contact, DAI.<br/>
		/// Flags: Blittable in Contact, DAI.<br/>
		/// Default: { StringId: 0 } in Contact, DAI.<br/>
		/// </remarks>
		ILocalizedStringReference String
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Speaker: 'LocalizedCharacter' in Contact, DAI.<br/>
		/// Flags: none in Contact, DAI.<br/>
		/// </remarks>
		ILocalizedCharacter? Speaker
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Listener: 'LocalizedCharacter' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		ILocalizedCharacter? Listener
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsTempLine: 'Boolean' in Contact, DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI.<br/>
		/// Default: false in Contact, DAI.<br/>
		/// </remarks>
		bool IsTempLine
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
