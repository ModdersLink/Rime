///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System.Collections.Generic;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization;

namespace RimeLib.Serialization.Types;

/// <summary>UISurveyQuestionCompData, in Havana, Warsaw.</summary>
public interface IUISurveyQuestionCompData : IUIComponentData
{
	/// <summary>In Havana, Warsaw.</summary>
	List<ISurveyButton> Buttons { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string LeftExtreme { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string Question { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string RightExtreme { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string Title { get; set; }
}
