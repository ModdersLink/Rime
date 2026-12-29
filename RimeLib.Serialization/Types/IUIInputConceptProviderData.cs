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
	/// UIInputConceptProviderData, declared in Excalibur, Genesis, Jupiter, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Genesis, Jupiter, Roboto.<br/>
	/// </remarks>
	public interface IUIInputConceptProviderData :
		IEntityData
	{
		/// <summary>
		/// The type of UIInputConceptProviderData.InputConcept, which differs between games.
		/// </summary>
		/// <remarks>
		/// InputConceptIdentifier: 'InputConceptIdentifier' from Excalibur, Roboto.<br/>
		/// InputConceptIdentifiers: 'InputConceptIdentifiers' from Genesis, Jupiter.<br/>
		/// </remarks>
		public union InputConceptUnion(InputConceptIdentifier, InputConceptIdentifiers);

		/// <remarks>
		/// InputMapName: 'CString' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: LayoutImmutable in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Default: "default" in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		string InputMapName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InputConcept: 'InputConceptIdentifier' in Excalibur, Roboto, 'InputConceptIdentifiers' in Genesis, Jupiter.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Default: -1384368388 in Excalibur, 0 in Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		InputConceptUnion InputConcept
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
