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
	/// UICreditsRollElementEntityData, declared in Contact, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, Morrison.<br/>
	/// </remarks>
	public interface IUICreditsRollElementEntityData :
		IUIElementEntityData,
		IUIWidgetsElementEntityData
	{
		/// <summary>
		/// The type of UICreditsRollElementEntityData.SectionTemplates, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IUIWidgetBlueprint?&gt;: 'UIWidgetBlueprint[]' from Contact.<br/>
		/// IList&lt;IRimeWidgetBlueprint?&gt;: 'RimeWidgetBlueprint[]' from Morrison.<br/>
		/// </remarks>
		public union SectionTemplatesUnion(IList<IUIWidgetBlueprint?>, IList<IRimeWidgetBlueprint?>);

		/// <summary>
		/// The type of UICreditsRollElementEntityData.EntryTemplates, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IUIWidgetBlueprint?&gt;: 'UIWidgetBlueprint[]' from Contact.<br/>
		/// IList&lt;IRimeWidgetBlueprint?&gt;: 'RimeWidgetBlueprint[]' from Morrison.<br/>
		/// </remarks>
		public union EntryTemplatesUnion(IList<IUIWidgetBlueprint?>, IList<IRimeWidgetBlueprint?>);

		/// <summary>
		/// The type of UICreditsRollElementEntityData.ItemTemplates, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IUIWidgetBlueprint?&gt;: 'UIWidgetBlueprint[]' from Contact.<br/>
		/// IList&lt;IRimeWidgetBlueprint?&gt;: 'RimeWidgetBlueprint[]' from Morrison.<br/>
		/// </remarks>
		public union ItemTemplatesUnion(IList<IUIWidgetBlueprint?>, IList<IRimeWidgetBlueprint?>);

		/// <remarks>
		/// CreditsRoll: 'CreditsRoll' in Contact, Morrison.<br/>
		/// Flags: none in Contact, Morrison.<br/>
		/// </remarks>
		ICreditsRoll? CreditsRoll
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SectionTemplates: 'UIWidgetBlueprint[]' in Contact, 'RimeWidgetBlueprint[]' in Morrison.<br/>
		/// Flags: none in Contact, Morrison.<br/>
		/// </remarks>
		SectionTemplatesUnion SectionTemplates
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EntryTemplates: 'UIWidgetBlueprint[]' in Contact, 'RimeWidgetBlueprint[]' in Morrison.<br/>
		/// Flags: none in Contact, Morrison.<br/>
		/// </remarks>
		EntryTemplatesUnion EntryTemplates
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ItemTemplates: 'UIWidgetBlueprint[]' in Contact, 'RimeWidgetBlueprint[]' in Morrison.<br/>
		/// Flags: none in Contact, Morrison.<br/>
		/// </remarks>
		ItemTemplatesUnion ItemTemplates
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScrollSpeed: 'Float32' in Contact, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Morrison.<br/>
		/// Default: 0.0 in Contact, Morrison.<br/>
		/// </remarks>
		float ScrollSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeDilation: 'Float32' in Contact, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Morrison.<br/>
		/// Default: 1.0 in Contact, Morrison.<br/>
		/// </remarks>
		float TimeDilation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FadeCurve: 'FloatCurve' in Contact, Morrison.<br/>
		/// Flags: none in Contact, Morrison.<br/>
		/// </remarks>
		IFloatCurve? FadeCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
