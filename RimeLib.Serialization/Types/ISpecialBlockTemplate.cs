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
	/// SpecialBlockTemplate, declared in Beyond, Incom, Morrison, Talladega, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Beyond, Incom, Morrison, Talladega, Walrus.<br/>
	/// </remarks>
	public interface ISpecialBlockTemplate
	{
		/// <summary>
		/// The type of SpecialBlockTemplate.RowTemplate, which differs between games.
		/// </summary>
		/// <remarks>
		/// IRimeWidgetBlueprint?: 'RimeWidgetBlueprint' from Beyond, Morrison, Talladega.<br/>
		/// IUIWidgetBlueprint?: 'UIWidgetBlueprint' from Incom, Walrus.<br/>
		/// </remarks>
		public union RowTemplateUnion(IRimeWidgetBlueprint?, IUIWidgetBlueprint?);

		/// <remarks>
		/// SpecialTypeName: 'CString' in Beyond, Incom, Morrison, Talladega, Walrus.<br/>
		/// Flags: LayoutImmutable in Beyond, Incom, Morrison, Talladega, Walrus.<br/>
		/// Default: "" in Beyond, Incom, Morrison, Talladega, Walrus.<br/>
		/// </remarks>
		string SpecialTypeName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RowTemplate: 'RimeWidgetBlueprint' in Beyond, Morrison, Talladega, 'UIWidgetBlueprint' in Incom, Walrus.<br/>
		/// Flags: none in Beyond, Incom, Morrison, Talladega, Walrus.<br/>
		/// </remarks>
		RowTemplateUnion RowTemplate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
