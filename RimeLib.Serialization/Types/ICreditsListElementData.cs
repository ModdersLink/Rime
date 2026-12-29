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
	/// CreditsListElementData, declared in Beyond, Incom, Morrison, Talladega, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Incom, Morrison, Talladega, Walrus.<br/>
	/// </remarks>
	public interface ICreditsListElementData :
		IRimeElementBaseData,
		IWSUIElementEntityData
	{
		/// <summary>
		/// The type of CreditsListElementData.RowTemplates, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IRimeWidgetBlueprint?&gt;: 'RimeWidgetBlueprint[]' from Beyond, Morrison, Talladega.<br/>
		/// IList&lt;IUIWidgetBlueprint?&gt;: 'UIWidgetBlueprint[]' from Incom, Walrus.<br/>
		/// </remarks>
		public union RowTemplatesUnion(IList<IRimeWidgetBlueprint?>, IList<IUIWidgetBlueprint?>);

		/// <remarks>
		/// SpecialBlockTemplates: 'SpecialBlockTemplate[]' in Beyond, Incom, Morrison, Talladega, Walrus.<br/>
		/// Flags: none in Beyond, Incom, Morrison, Talladega, Walrus.<br/>
		/// </remarks>
		IList<ISpecialBlockTemplate> SpecialBlockTemplates
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CreditsData: 'CreditsDataAsset' in Beyond, Incom, Morrison, Talladega, Walrus.<br/>
		/// Flags: none in Beyond, Incom, Morrison, Talladega, Walrus.<br/>
		/// </remarks>
		ICreditsDataAsset? CreditsData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RowTemplates: 'RimeWidgetBlueprint[]' in Beyond, Morrison, Talladega, 'UIWidgetBlueprint[]' in Incom, Walrus.<br/>
		/// Flags: none in Beyond, Incom, Morrison, Talladega, Walrus.<br/>
		/// </remarks>
		RowTemplatesUnion RowTemplates
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScrollSpeed: 'Float32' in Beyond, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison, Talladega.<br/>
		/// Default: 100.0 in Beyond, Morrison, Talladega.<br/>
		/// </remarks>
		float ScrollSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScrollTime: 'Float32' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: 5.0 in Incom, Walrus.<br/>
		/// </remarks>
		float ScrollTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
