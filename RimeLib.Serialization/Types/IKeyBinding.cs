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
	/// KeyBinding, declared in Beyond, Incom, Morrison, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Incom, Morrison, Walrus, Whiteshark.<br/>
	/// </remarks>
	public interface IKeyBinding :
		IDataContainer
	{
		/// <summary>
		/// The type of KeyBinding.ConceptName, which differs between games.
		/// </summary>
		/// <remarks>
		/// IBWLocalizedStringReference: 'BWLocalizedStringReference' from Beyond, Morrison.<br/>
		/// ILocalizedStringId?: 'LocalizedStringId' from Incom, Walrus.<br/>
		/// string: 'CString' from Whiteshark.<br/>
		/// </remarks>
		public union ConceptNameUnion(IBWLocalizedStringReference, ILocalizedStringId?, string);

		/// <summary>
		/// The type of KeyBinding.ConceptIdentifier, which differs between games.
		/// </summary>
		/// <remarks>
		/// InputConceptIdentifier: 'InputConceptIdentifier' from Beyond, Morrison.<br/>
		/// int: 'Int32' from Incom.<br/>
		/// </remarks>
		public union ConceptIdentifierUnion(InputConceptIdentifier, int);

		/// <remarks>
		/// Actions: 'KeyBindingAction[]' in Beyond, Incom, Morrison, Walrus, Whiteshark.<br/>
		/// Flags: none in Beyond, Incom, Morrison, Walrus, Whiteshark.<br/>
		/// </remarks>
		IList<IKeyBindingAction?> Actions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ActionMapId: 'CString' in Beyond, Incom, Morrison.<br/>
		/// Flags: LayoutImmutable in Beyond, Incom, Morrison.<br/>
		/// Default: "" in Beyond, Incom, Morrison.<br/>
		/// </remarks>
		string ActionMapId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ConceptName: 'BWLocalizedStringReference' in Beyond, Morrison, 'LocalizedStringId' in Incom, Walrus, 'CString' in Whiteshark.<br/>
		/// Flags: Blittable in Beyond, Morrison, none in Incom, Walrus, LayoutImmutable in Whiteshark.<br/>
		/// Default: { StringId: 0 } in Beyond, Morrison, "" in Whiteshark.<br/>
		/// </remarks>
		ConceptNameUnion ConceptName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ConceptIdentifier: 'InputConceptIdentifier' in Beyond, Morrison, 'Int32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Incom, Morrison.<br/>
		/// Default: -1384368388 in Beyond, Morrison, 0 in Incom.<br/>
		/// </remarks>
		ConceptIdentifierUnion ConceptIdentifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HeaderName: 'BWLocalizedStringReference' in Beyond, Morrison.<br/>
		/// Flags: Blittable in Beyond, Morrison.<br/>
		/// Default: { StringId: 0 } in Beyond, Morrison.<br/>
		/// </remarks>
		IBWLocalizedStringReference HeaderName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Index: 'Int32' in Beyond, Incom, Morrison, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Incom, Morrison, Walrus, Whiteshark.<br/>
		/// Default: 0 in Beyond, Incom, Morrison, Walrus, Whiteshark.<br/>
		/// </remarks>
		int Index
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsHeader: 'Boolean' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: false in Beyond, Morrison.<br/>
		/// </remarks>
		bool IsHeader
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsNegated: 'Boolean' in Beyond, Incom, Morrison, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Incom, Morrison, Walrus, Whiteshark.<br/>
		/// Default: false in Beyond, Incom, Morrison, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool IsNegated
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsEssentialKey: 'Boolean' in Beyond, Incom, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Incom, Morrison.<br/>
		/// Default: false in Beyond, Incom, Morrison.<br/>
		/// </remarks>
		bool IsEssentialKey
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsSigned: 'Boolean' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: false in Beyond, Morrison.<br/>
		/// </remarks>
		bool IsSigned
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SupportGamepad: 'Boolean' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: false in Beyond, Morrison.<br/>
		/// </remarks>
		bool SupportGamepad
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SupportKeyboard: 'Boolean' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: false in Beyond, Morrison.<br/>
		/// </remarks>
		bool SupportKeyboard
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SupportMouse: 'Boolean' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: false in Beyond, Morrison.<br/>
		/// </remarks>
		bool SupportMouse
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CanUnbind: 'Boolean' in Beyond, Incom, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Incom, Morrison.<br/>
		/// Default: false in Beyond, Incom, Morrison.<br/>
		/// </remarks>
		bool CanUnbind
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ConceptNameAxisMerged: 'LocalizedStringId' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		ILocalizedStringId? ConceptNameAxisMerged
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FilterChildInfo: 'KeyBindingFilterChildInfo' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IKeyBindingFilterChildInfo? FilterChildInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SupportedDeviceType: 'UInt32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 0 in Incom.<br/>
		/// </remarks>
		uint SupportedDeviceType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InputFilterType: 'InputActionFilterType' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 0 in Incom.<br/>
		/// </remarks>
		InputActionFilterType InputFilterType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsFilterChildInfo: 'Boolean' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: false in Incom.<br/>
		/// </remarks>
		bool IsFilterChildInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsFilterParent: 'Boolean' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: false in Incom.<br/>
		/// </remarks>
		bool IsFilterParent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
