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
	/// UIInputDisplayEntityData, declared in Excalibur, Genesis, Jupiter, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Genesis, Jupiter, Roboto.<br/>
	/// </remarks>
	public interface IUIInputDisplayEntityData :
		IEntityData
	{
		/// <summary>
		/// The type of UIInputDisplayEntityData.InputConcept, which differs between games.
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
		/// DynamicInputMapName: 'CString' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: LayoutImmutable in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Default: "default" in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		string DynamicInputMapName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InputDisplayMetadata: 'UIInputDisplayMetadata' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: none in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		IUIInputDisplayMetadata? InputDisplayMetadata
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

		/// <remarks>
		/// DynamicInputConcept: 'Int32' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Default: 0 in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		int DynamicInputConcept
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DynamicInputTypeOverride: 'FetchInputType' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: 0 in Excalibur.<br/>
		/// </remarks>
		FetchInputType DynamicInputTypeOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
