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
	/// WrapSaveSlotManagerButtonMappings, declared in Genesis, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Genesis, Blittable | Homogeneous | ValueType in Roboto.<br/>
	/// </remarks>
	public interface IWrapSaveSlotManagerButtonMappings
	{
		/// <summary>
		/// The type of WrapSaveSlotManagerButtonMappings.ModifierButton, which differs between games.
		/// </summary>
		/// <remarks>
		/// InputConceptIdentifiers: 'InputConceptIdentifiers' from Genesis.<br/>
		/// InputConceptIdentifier: 'InputConceptIdentifier' from Roboto.<br/>
		/// </remarks>
		public union ModifierButtonUnion(InputConceptIdentifiers, InputConceptIdentifier);

		/// <summary>
		/// The type of WrapSaveSlotManagerButtonMappings.SaveButton, which differs between games.
		/// </summary>
		/// <remarks>
		/// InputConceptIdentifiers: 'InputConceptIdentifiers' from Genesis.<br/>
		/// InputConceptIdentifier: 'InputConceptIdentifier' from Roboto.<br/>
		/// </remarks>
		public union SaveButtonUnion(InputConceptIdentifiers, InputConceptIdentifier);

		/// <remarks>
		/// ModifierButton: 'InputConceptIdentifiers' in Genesis, 'InputConceptIdentifier' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: 154 in Genesis, 2009811455 in Roboto.<br/>
		/// </remarks>
		ModifierButtonUnion ModifierButton
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SaveButton: 'InputConceptIdentifiers' in Genesis, 'InputConceptIdentifier' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: 79 in Genesis, 2009811455 in Roboto.<br/>
		/// </remarks>
		SaveButtonUnion SaveButton
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
