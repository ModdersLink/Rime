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
	/// JournalTextData, declared in Contact, DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, ValueType in DAI.<br/>
	/// </remarks>
	public interface IJournalTextData :
		IJournalContentData
	{
		/// <remarks>
		/// ContentType: 'JournalContentType' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 0 in DAI.<br/>
		/// </remarks>
		new JournalContentType ContentType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Hash: 'UInt32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 0 in DAI.<br/>
		/// </remarks>
		new uint Hash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisplayConditions: 'PlotConditionReference[]' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		new IList<IPlotConditionReference> DisplayConditions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HideConditions: 'PlotConditionReference[]' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		new IList<IPlotConditionReference> HideConditions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TextReference: 'LocalizedStringReference' in DAI.<br/>
		/// Flags: Blittable in DAI.<br/>
		/// Default: { StringId: 0 } in DAI.<br/>
		/// </remarks>
		new ILocalizedStringReference TextReference
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
